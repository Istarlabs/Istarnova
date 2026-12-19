#region "Header"

// File: DialogService.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Istarnova.Avalonia.Hosting;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;

#endregion

namespace Istarnova.Avalonia.Dialogs;

/// <summary>
///     Opens the dialogs in windows of their own, owned by the application's active window.
/// </summary>
/// <param name="ownerProvider">
///     The window dialogs belong to; by default the active window of a desktop application, else its main window.
/// </param>
public sealed class DialogService(Func<Window?>? ownerProvider = null) : IDialogService
{
    #region "Constants"

    private const double MessageWidth = 440.0;

    #endregion

    #region "Methods"

    /// <inheritdoc />
    public Task<DialogResult> ShowDialogAsync<TDialog>(object content, DialogOptions? options = null)
        where TDialog : Control, new()
        => ShowAsync(new TDialog(), content, options ?? new());

    /// <inheritdoc />
    public Task<DialogResult> ShowConfirmationAsync(
        string message,
        string? primaryText = null,
        string? secondaryText = null,
        string? title = null,
        string? checkBoxText = null)
    {
        var body = MessageBody(message, glyph: null);
        CheckBox? checkBox = null;

        if (checkBoxText is not null)
        {
            checkBox = new() { Content = checkBoxText };
            body.Children.Add(checkBox);
        }

        return ShowAsync(body, null, new()
        {
            Title = title ?? DialogResources.ConfirmationTitle,
            Width = MessageWidth,
            PrimaryAction = primaryText ?? DialogResources.Yes,
            SecondaryAction = secondaryText ?? DialogResources.No,
            DefaultButton = DialogDefaultButton.Secondary,
            PrimaryValue = () => checkBox?.IsChecked == true
        });
    }

    /// <inheritdoc />
    public Task<DialogResult> ShowErrorAsync(string message, string? title = null, string? primaryText = null)
        => ShowMessageAsync(message, title ?? FluentLibraryResources.MessageBox_Error, primaryText, "✖");

    /// <inheritdoc />
    public Task<DialogResult> ShowInfoAsync(string message, string? title = null, string? primaryText = null)
        => ShowMessageAsync(message, title ?? FluentLibraryResources.MessageBox_Information, primaryText, "ℹ");

    /// <inheritdoc />
    public Task<DialogResult> ShowSuccessAsync(string message, string? title = null, string? primaryText = null)
        => ShowMessageAsync(message, title ?? FluentLibraryResources.MessageBox_Success, primaryText, "✔");

    /// <inheritdoc />
    public Task<DialogResult> ShowWarningAsync(string message, string? title = null, string? primaryText = null)
        => ShowMessageAsync(message, title ?? FluentLibraryResources.MessageBox_Warning, primaryText, "⚠");

    /// <inheritdoc />
    public async Task<string?> ShowTextPromptAsync(string title, string initialText = "", bool multiline = false)
    {
        var input = new TextBox
        {
            Text = initialText,
            AcceptsReturn = multiline,
            TextWrapping = multiline
                ? TextWrapping.Wrap
                : TextWrapping.NoWrap,
            MinHeight = multiline
                ? 140.0
                : 0.0,
            Margin = new(20.0)
        };
        input.AttachedToVisualTree += (_, _) =>
        {
            input.Focus();
            input.SelectAll();
        };

        var result = await ShowAsync(input, null, new()
        {
            Title = title,
            Width = 480.0,
            PrimaryAction = FluentLibraryResources.MessageBox_ButtonOk,
            SecondaryAction = DialogResources.Cancel,
            DefaultButton = multiline
                ? DialogDefaultButton.None
                : DialogDefaultButton.Primary,
            PrimaryValue = () => input.Text ?? string.Empty
        });

        return result.Cancelled
            ? null
            : result.GetValue<string>();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> PickFilesToOpenAsync(
        string? title = null,
        bool allowMultiple = false,
        IReadOnlyList<FilePickerFileType>? fileTypes = null)
    {
        if (Owner()?.StorageProvider is not { CanOpen: true } storage)
        {
            return [];
        }

        var files = await storage.OpenFilePickerAsync(new()
        {
            Title = title,
            AllowMultiple = allowMultiple,
            FileTypeFilter = fileTypes
        });

        return [.. files.Select(file => file.TryGetLocalPath()).OfType<string>()];
    }

    /// <inheritdoc />
    public async Task<string?> PickFileToSaveAsync(
        string? title = null,
        string? suggestedFileName = null,
        IReadOnlyList<FilePickerFileType>? fileTypes = null)
    {
        if (Owner()?.StorageProvider is not { CanSave: true } storage)
        {
            return null;
        }

        var file = await storage.SaveFilePickerAsync(new()
        {
            Title = title,
            SuggestedFileName = suggestedFileName,
            FileTypeChoices = fileTypes,
            ShowOverwritePrompt = true
        });

        return file?.TryGetLocalPath();
    }

    /// <inheritdoc />
    public async Task<string?> PickFolderAsync(string? title = null)
    {
        if (Owner()?.StorageProvider is not { CanPickFolder: true } storage)
        {
            return null;
        }

        var folders = await storage.OpenFolderPickerAsync(new() { Title = title });

        return folders.Count > 0
            ? folders[0].TryGetLocalPath()
            : null;
    }

    private static StackPanel MessageBody(string message, string? glyph)
    {
        var text = new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap };
        var body = new StackPanel { Spacing = 12.0, Margin = new(20.0) };

        if (glyph is null)
        {
            body.Children.Add(text);

            return body;
        }

        var row = new DockPanel();
        var icon = new TextBlock
        {
            Text = glyph,
            FontSize = 28.0,
            Margin = new(0.0, 0.0, 16.0, 0.0),
            VerticalAlignment = VerticalAlignment.Top
        };
        DockPanel.SetDock(icon, Dock.Left);
        row.Children.Add(icon);
        row.Children.Add(text);
        body.Children.Add(row);

        return body;
    }

    private Window? Owner()
        => ownerProvider is null
            ? ActiveWindow.Find()
            : ownerProvider();

    private Task<DialogResult> ShowMessageAsync(string message, string title, string? primaryText, string glyph)
        => ShowAsync(MessageBody(message, glyph), null, new()
        {
            Title = title,
            Width = MessageWidth,
            PrimaryAction = primaryText ?? FluentLibraryResources.MessageBox_ButtonOk
        });

    private async Task<DialogResult> ShowAsync(Control view, object? content, DialogOptions options)
    {
        var window = new DialogWindow(view, options);

        if (content is not null)
        {
            if (content is IDialogContentComponent component)
            {
                component.Dialog = window;
            }

            view.DataContext = content;
        }

        if (Owner() is { IsVisible: true } owner)
        {
            await window.ShowDialog(owner);
        }
        else
        {
            window.Show();
        }

        return await window.Result;
    }

    #endregion
}
