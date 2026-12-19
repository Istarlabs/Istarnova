#region "Header"

// File: FormFieldTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Avalonia.LogicalTree;
using Istarnova.Avalonia.Forms;

#endregion

namespace Istarnova.Tests.Avalonia.Forms;

public sealed class FormFieldTests
{
    [Fact]
    public Task TextField_ShouldKeepValueAndEditorInStep_BothWays()
        => HeadlessSession.RunAsync(() =>
        {
            var field = new FormTextField { Value = "first" };
            var editor = field.GetLogicalDescendants().OfType<TextBox>().Single();

            editor.Text.Should().Be("first");
            editor.Text = "typed";
            field.Value.Should().Be("typed");
        });

    [Fact]
    public Task Label_ShouldSayRequired_AndShareTheFormsLabelColumn()
        => HeadlessSession.RunAsync(() =>
        {
            var field = new FormNumberField { Label = "Port", Required = true };

            Label(field).Text.Should().Be("Port *");
            field.ColumnDefinitions[0].SharedSizeGroup.Should().Be(FormFieldBase.LabelColumnGroup);
            Grid.GetColumn(field.GetLogicalDescendants().OfType<NumericUpDown>().Single()).Should().Be(1);
        });

    [Fact]
    public Task Full_ShouldPutTheLabelAboveAnEditorOfTheWholeWidth()
        => HeadlessSession.RunAsync(() =>
        {
            var field = new FormTextAreaField { Label = "Trackers", Full = true };
            var editor = field.GetLogicalDescendants().OfType<TextBox>().Single();

            Grid.GetRow(editor).Should().Be(1);
            Grid.GetColumnSpan(editor).Should().Be(2);
            editor.AcceptsReturn.Should().BeTrue();
        });

    [Fact]
    public Task CheckboxField_ShouldShowItsLabelInTheBox()
        => HeadlessSession.RunAsync(() =>
        {
            var field = new FormCheckboxField { Label = "Start at once", Value = true };
            var box = field.GetLogicalDescendants().OfType<CheckBox>().Single();

            box.Content.Should().Be("Start at once");
            box.IsChecked.Should().BeTrue();
            Label(field).IsVisible.Should().BeFalse();
        });

    [Fact]
    public Task ReadOnly_ShouldKeepTheTextSelectable_AndDisabled_ShouldNot()
        => HeadlessSession.RunAsync(() =>
        {
            var field = new FormTextField { ReadOnly = true };
            var editor = field.GetLogicalDescendants().OfType<TextBox>().Single();

            editor.IsReadOnly.Should().BeTrue();
            editor.IsEnabled.Should().BeTrue();

            field.Disabled = true;
            field.IsEnabled.Should().BeFalse();
        });

    [Fact]
    public Task FormField_ShouldPlaceItsOwnEditorBesideTheLabel()
        => HeadlessSession.RunAsync(() =>
        {
            var slider = new Slider();
            var field = new FormField { Label = "Volume" };

            field.Children.Add(slider);

            Grid.GetColumn(slider).Should().Be(1);
        });

    private static TextBlock Label(FormFieldBase field)
        => field.Children.OfType<TextBlock>().First();
}
