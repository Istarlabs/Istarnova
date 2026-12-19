#region "Header"

// File: SecretServiceStoreTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Runtime.Versioning;
using Istarnova.Security.SecretService;

#endregion

namespace Istarnova.Tests.Security;

/// <summary>
///     The store against a stand-in for <c>secret-tool</c> that records what it was given; never against the real
///     Secret Service.
/// </summary>
public sealed class SecretServiceStoreTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("istarnova-secret-").FullName;

    public void Dispose()
        => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void EntryName_ShouldMatchKwalletsEntry()
        => new SecretServiceStore("qbittorrentremote").EntryName("tower").Should().Be("qbittorrentremote/tower");

    [Fact]
    public async Task ReadAndWrite_ShouldReportNothing_WhenSecretToolIsMissing()
    {
        var store = new SecretServiceStore("app", Path.Combine(_folder, "missing-secret-tool"));
        var cancellationToken = TestContext.Current.CancellationToken;

        (await store.ReadAsync("tower", cancellationToken)).Should().BeNull();
        (await store.WriteAsync("tower", "secret", cancellationToken)).Should().BeFalse();
    }

    [Fact]
    public async Task WriteAndRead_ShouldPassTheSecretThroughStandardStreams_NeverAsAnArgument()
    {
        if (OperatingSystem.IsWindows())
        {
            Assert.Skip("the stand-in is a shell script");
        }

        var store = new SecretServiceStore("app", CreateStandIn());
        var cancellationToken = TestContext.Current.CancellationToken;

        (await store.WriteAsync("tower", "pässwörd with spaces", cancellationToken)).Should().BeTrue();
        (await store.ReadAsync("tower", cancellationToken)).Should().Be("stored secret");

        var arguments = await File.ReadAllTextAsync(Path.Combine(_folder, "arguments"), cancellationToken);
        var input = await File.ReadAllTextAsync(Path.Combine(_folder, "input"), cancellationToken);

        arguments.Should().Contain("store --label=Passwords/app/tower server Passwords user app/tower")
            .And.Contain("lookup server Passwords user app/tower")
            .And.NotContain("pässwörd");
        input.Should().Contain("pässwörd with spaces");
    }

    [UnsupportedOSPlatform("windows")]
    private string CreateStandIn()
    {
        var path = Path.Combine(_folder, "secret-tool");
        File.WriteAllText(path, $"""
            #!/bin/sh
            echo "$*" >> '{_folder}/arguments'
            cat >> '{_folder}/input'
            [ "$1" = lookup ] && printf 'stored secret'
            exit 0
            """);
        File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);

        return path;
    }
}
