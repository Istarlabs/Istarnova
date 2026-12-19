#region "Header"

// File: DialogServiceTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Istarnova.Avalonia.Dialogs;
using Istarnova.Dialogs;
using Istarnova.Tests.BlazorFluentUI;

#endregion

namespace Istarnova.Tests.Avalonia.Dialogs;

public sealed class DialogServiceTests
{
    [Fact]
    public Task ShowDialogAsync_ShouldHandTheViewModelTheDialog_AndReturnWhatItClosedWith()
        => HeadlessSession.RunAsync(async () =>
        {
            var (owner, service) = Open();
            var viewModel = new TestDialogViewModel("Ibuprofen");

            var showing = service.ShowDialogAsync<TestDialogView>(viewModel, new() { Title = "Edit" });
            var dialog = Dialog(owner);

            dialog.Title.Should().Be("Edit");
            dialog.GetLogicalDescendants().OfType<TestDialogView>().Single().DataContext.Should().BeSameAs(viewModel);
            await viewModel.SaveAsync();

            var result = await showing;
            result.Cancelled.Should().BeFalse();
            result.GetValue<FluentDialogResult<string>>()!.Result.IsOkUpdate().Should().BeTrue();
            result.GetValue<FluentDialogResult<string>>()!.Data.Should().Be("Ibuprofen");
            owner.Close();
        });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task ShowConfirmationAsync_ShouldConfirmWithPrimary_AndReportTheCheckBox(bool tick)
        => HeadlessSession.RunAsync(async () =>
        {
            using var _ = new CultureScope("de");
            var (owner, service) = Open();

            var showing = service.ShowConfirmationAsync("Delete 2 torrents?", checkBoxText: "Also delete the files");
            var dialog = Dialog(owner);
            var buttons = Buttons(dialog);

            dialog.Title.Should().Be("Bestätigung");
            buttons.Select(button => button.Content).Should().Equal("Nein", "Ja");
            buttons[0].IsDefault.Should().BeTrue("Enter must not confirm by reflex");
            dialog.GetLogicalDescendants().OfType<CheckBox>().Single().IsChecked = tick;
            Click(buttons[1]);

            var result = await showing;
            result.Cancelled.Should().BeFalse();
            result.Value.Should().Be(tick);
            owner.Close();
        });

    [Fact]
    public Task Escape_ShouldCancel()
        => HeadlessSession.RunAsync(async () =>
        {
            var (owner, service) = Open();

            var showing = service.ShowConfirmationAsync("Sure?");
            Dialog(owner).KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);

            (await showing).Cancelled.Should().BeTrue();
            owner.Close();
        });

    [Fact]
    public Task ClosingTheWindow_ShouldCancel()
        => HeadlessSession.RunAsync(async () =>
        {
            var (owner, service) = Open();

            var showing = service.ShowDialogAsync<TestDialogView>(new TestDialogViewModel("x"));
            Dialog(owner).Close();

            (await showing).Should().Be(DialogResult.Cancel);
            owner.Close();
        });

    [Theory]
    [InlineData(true, "renamed")]
    [InlineData(false, null)]
    public Task ShowTextPromptAsync_ShouldReturnTheText_OrNullWhenCancelled(bool confirm, string? expected)
        => HeadlessSession.RunAsync(async () =>
        {
            var (owner, service) = Open();

            var showing = service.ShowTextPromptAsync("New name", "old");
            var dialog = Dialog(owner);
            dialog.GetLogicalDescendants().OfType<TextBox>().Single().Text = "renamed";
            Click(Buttons(dialog)[confirm ? 1 : 0]);

            (await showing).Should().Be(expected);
            owner.Close();
        });

    [Fact]
    public Task ShowWarningAsync_ShouldOfferOneButton_WithTheLanguagesTitle()
        => HeadlessSession.RunAsync(async () =>
        {
            using var _ = new CultureScope("en");
            var (owner, service) = Open();

            var showing = service.ShowWarningAsync("Disk almost full");
            var dialog = Dialog(owner);

            dialog.Title.Should().Be("Warning");
            Buttons(dialog).Should().ContainSingle();
            Click(Buttons(dialog)[0]);

            (await showing).Cancelled.Should().BeFalse();
            owner.Close();
        });

    internal static (Window Owner, DialogService Service) Open()
    {
        var owner = new Window();
        owner.Show();

        return (owner, new DialogService(() => owner));
    }

    internal static Window Dialog(Window owner)
    {
        Dispatcher.UIThread.RunJobs();

        return owner.OwnedWindows.Should().ContainSingle().Subject;
    }

    internal static List<Button> Buttons(Window dialog)
        => [.. dialog.GetVisualDescendants().OfType<Button>().Where(button => button is not ToggleButton)];

    internal static void Click(Button button)
        => button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
}
