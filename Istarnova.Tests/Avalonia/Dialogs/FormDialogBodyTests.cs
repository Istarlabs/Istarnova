#region "Header"

// File: FormDialogBodyTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;
using Istarnova.Avalonia.Dialogs;
using Istarnova.Tests.BlazorFluentUI;

#endregion

namespace Istarnova.Tests.Avalonia.Dialogs;

public sealed class FormDialogBodyTests
{
    [Fact]
    public Task Footer_ShouldSaveThroughTheCommand_InTheLanguage_AndWaitWhileBusy()
        => HeadlessSession.RunAsync(() =>
        {
            using var _ = new CultureScope("de");
            var saved = 0;
            var body = new FormDialogBody { Title = "Wirkstoff", SaveCommand = new RelayCommand(() => saved++) };
            var window = Show(body);
            var buttons = DialogServiceTests.Buttons(window);

            buttons.Select(button => button.Content).Should().Equal("Abbrechen", "Speichern");
            buttons[1].Command!.Execute(null);
            saved.Should().Be(1);

            body.IsBusy = true;
            buttons.Should().OnlyContain(button => !button.IsEnabled);

            body.IsBusy = false;
            body.CanSave = false;
            buttons[1].IsEnabled.Should().BeFalse();
            buttons[0].IsEnabled.Should().BeTrue();
            window.Close();
        });

    [Fact]
    public Task ErrorMessage_ShouldShowOnlyWhenThereIsOne()
        => HeadlessSession.RunAsync(() =>
        {
            var body = new FormDialogBody();
            var window = Show(body);
            var error = window.GetVisualDescendants().OfType<TextBlock>().Single(text => Equals(text.Foreground, Brushes.IndianRed));

            error.IsVisible.Should().BeFalse();
            body.ErrorMessage = "Name exists";
            error.IsVisible.Should().BeTrue();
            error.Text.Should().Be("Name exists");
            window.Close();
        });

    [Fact]
    public Task Cancel_ShouldCancelTheDialogItSitsIn()
        => HeadlessSession.RunAsync(async () =>
        {
            var (owner, _) = DialogServiceTests.Open();
            var dialog = new DialogWindow(new FormDialogBody(), new());
            var showing = dialog.ShowDialog(owner);
            Dispatcher.UIThread.RunJobs();

            DialogServiceTests.Click(DialogServiceTests.Buttons(dialog)[0]);
            await showing;

            (await dialog.Result).Cancelled.Should().BeTrue();
            owner.Close();
        });

    private static Window Show(Control body)
    {
        var window = new Window { Content = body };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        return window;
    }
}
