#region "Header"

// File: FormBuilderViewTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Text.Json.Nodes;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Istarnova.Avalonia.Forms;
using Istarnova.Avalonia.Forms.Builder;
using Istarnova.Tests.BlazorFluentUI;

#endregion

namespace Istarnova.Tests.Avalonia.Forms.Builder;

public sealed class FormBuilderViewTests
{
    [Fact]
    public Task CreateField_ShouldUseTheHandWrittenFields_BoundToTheValue()
        => HeadlessSession.RunAsync(() =>
        {
            using var _ = new CultureScope("de");
            JsonObject stored = new() { ["limit"] = 10, ["on"] = true, ["mode"] = "b" };

            var number = Field<FormNumberField>(new("limit", "Limit", FormFieldKind.Number, Minimum: -1m, Maximum: 100m), stored);
            var toggle = Field<FormCheckboxField>(new("on", "On", FormFieldKind.Toggle), stored);
            var choice = Field<FormSelectField>(new("mode", "Mode", FormFieldKind.Choice,
                Choices: [new("a", "A"), new("b", "B")]), stored);
            var password = Field<FormTextField>(new("pw", "Password", FormFieldKind.Password), stored);

            number.Field.Minimum.Should().Be(-1m);
            number.Field.Maximum.Should().Be(100m);
            number.Field.Value.Should().Be(10m);
            number.Field.Value = 20m;
            number.Value.Number.Should().Be(20m);

            toggle.Field.Value.Should().BeTrue();
            choice.Field.Value.Should().Be(choice.Value.Definition.Choices![1]);

            password.Field.Password.Should().BeTrue();
            password.Field.Placeholder.Should().Be("Leer lassen, um das bisherige zu behalten");
        });

    [Fact]
    public Task Sections_ShouldBecomeTabs()
        => HeadlessSession.RunAsync(() =>
        {
            var view = new FormBuilderView
            {
                Sections = FormSection.Build(
                    [new("One", [new("a", "A", FormFieldKind.Text)]), new("Two", [new("b", "B", FormFieldKind.Text)])],
                    new() { ["a"] = "x", ["b"] = "y" })
            };

            var tabs = view.GetLogicalDescendants().OfType<TabControl>().Single();
            tabs.ItemCount.Should().Be(2);
            tabs.SelectedIndex.Should().Be(0);
        });

    private static (TField Field, FormFieldValue Value) Field<TField>(FormFieldDefinition definition, JsonObject stored)
        where TField : FormFieldBase
    {
        var value = new FormFieldValue(definition, stored);

        return (FormBuilderView.CreateField(value).Should().BeOfType<TField>().Subject, value);
    }
}
