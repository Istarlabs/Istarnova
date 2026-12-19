#region "Header"

// File: FormFieldValueTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Text.Json.Nodes;
using Istarnova.Avalonia.Forms.Builder;

#endregion

namespace Istarnova.Tests.Avalonia.Forms.Builder;

public sealed class FormFieldValueTests
{
    private static readonly JsonObject Stored = JsonNode.Parse("""
        {
          "dht": true,
          "dl_limit": 2097152,
          "ratio": 1.5,
          "save_path": "/data",
          "encryption": 1,
          "proxy_type": "socks5"
        }
        """)!.AsObject();

    private static readonly FormSectionDefinition[] Sections =
    [
        new("Connection",
        [
            new("dht", "DHT", FormFieldKind.Toggle),
            new("dl_limit", "Download limit (KiB/s)", FormFieldKind.Number, Scale: 1024L, Minimum: 0m),
            new("encryption", "Encryption", FormFieldKind.Choice,
                Choices: [new("0", "Prefer"), new("1", "Force"), new("2", "Off")], NumericChoice: true),
            new("web_ui_password", "Password", FormFieldKind.Password),
            new("not_on_this_server", "Missing", FormFieldKind.Text)
        ]),
        new("Downloads",
        [
            new("save_path", "Save path", FormFieldKind.Text),
            new("ratio", "Ratio", FormFieldKind.Decimal),
            new("proxy_type", "Proxy", FormFieldKind.Choice, Choices: [new("http", "HTTP"), new("socks5", "SOCKS5")])
        ]),
        new("Empty", [new("absent", "Absent", FormFieldKind.Toggle)])
    ];

    [Fact]
    public void Build_ShouldLoadInTheShownUnit_AndLeaveOutWhatTheValuesLack()
    {
        var sections = FormSection.Build(Sections, Stored);

        sections.Select(section => section.Title).Should().Equal("Connection", "Downloads");
        var connection = sections[0].Fields;
        connection.Select(field => field.Definition.Key).Should().Equal("dht", "dl_limit", "encryption", "web_ui_password");
        connection[0].Toggle.Should().BeTrue();
        connection[1].Number.Should().Be(2048m);
        connection[2].Choice!.Label.Should().Be("Force");
        connection[3].Text.Should().BeEmpty();
        sections[1].Fields[1].Number.Should().Be(1.5m);
        sections[1].Fields[2].Choice!.Value.Should().Be("socks5");
    }

    [Fact]
    public void Changes_ShouldBeEmpty_UntilSomethingChanges()
        => FormSection.Changes(FormSection.Build(Sections, Stored)).Count.Should().Be(0);

    [Fact]
    public void Changes_ShouldHoldOnlyTheChangedValues_InTheStoredUnitAndType()
    {
        var sections = FormSection.Build(Sections, Stored);
        var connection = sections[0].Fields;
        var downloads = sections[1].Fields;

        connection[0].Toggle = false;
        connection[1].Number = 512m;
        connection[2].Choice = connection[2].Definition.Choices![2];
        connection[3].Text = "secret";
        downloads[2].Choice = downloads[2].Definition.Choices![0];

        FormSection.Changes(sections).ToJsonString().Should()
            .Be("""{"dht":false,"dl_limit":524288,"encryption":2,"web_ui_password":"secret","proxy_type":"http"}""");
    }

    [Fact]
    public void Password_ShouldCountAsUnchanged_WhileEmpty()
    {
        var password = new FormFieldValue(new("pw", "Password", FormFieldKind.Password), []);

        password.IsAvailable.Should().BeTrue();
        password.IsChanged.Should().BeFalse();
    }

    [Fact]
    public void ClearedNumber_ShouldNotCountAsAChange()
    {
        var limit = FormSection.Build(Sections, Stored)[0].Fields[1];

        limit.Number = null;

        limit.IsChanged.Should().BeFalse();
    }
}
