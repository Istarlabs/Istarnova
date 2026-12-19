#region "Header"

// File: DialogWindow.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;

#endregion

namespace Istarnova.Avalonia.Dialogs;

/// <summary>
///     The window every dialog opens in: the dialog's view, a footer when the options ask for one, and the result once it
///     closes. Closing it any other way than through <see cref="IDialogInstance" /> counts as cancelled.
/// </summary>
internal sealed class DialogWindow : Window, IDialogInstance
{
    #region "Fields"

    private readonly TaskCompletionSource<DialogResult> _result = new(TaskCreationOptions.RunContinuationsAsynchronously);

    #endregion

    #region "Constructor"

    public DialogWindow(Control view, DialogOptions options)
    {
        Options = options;
        Title = options.Title;
        CanResize = options.CanResize;
        ShowInTaskbar = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        SizeToContent = (options.Width, options.Height) switch
        {
            (null, null) => SizeToContent.WidthAndHeight,
            (null, _) => SizeToContent.Width,
            (_, null) => SizeToContent.Height,
            _ => SizeToContent.Manual
        };

        if (options.Width is { } width)
        {
            Width = width;
        }

        if (options.Height is { } height)
        {
            Height = height;
        }

        var layout = new DockPanel();

        if (CreateFooter(view, options) is { } footer)
        {
            DockPanel.SetDock(footer, Dock.Bottom);
            layout.Children.Add(footer);
        }

        layout.Children.Add(view);
        Content = layout;
        Closed += (_, _) => _result.TrySetResult(DialogResult.Cancel);
    }

    #endregion

    #region "Properties"

    /// <inheritdoc />
    public DialogOptions Options { get; }

    /// <inheritdoc />
    public Task<DialogResult> Result
        => _result.Task;

    #endregion

    #region "Methods"

    /// <inheritdoc />
    public Task CancelAsync()
        => CloseAsync(DialogResult.Cancel);

    /// <inheritdoc />
    public Task CloseAsync()
        => CloseAsync(DialogResult.Ok());

    /// <inheritdoc />
    public Task CloseAsync<TValue>(TValue value)
        => CloseAsync(DialogResult.Ok(value));

    /// <inheritdoc />
    public Task CloseAsync(DialogResult result)
    {
        _result.TrySetResult(result);
        Close();

        return Task.CompletedTask;
    }

    /// <summary>
    ///     The dialog a control sits in, for the bodies' buttons; <see langword="null" /> outside a dialog.
    /// </summary>
    internal static IDialogInstance? Of(Control control)
        => TopLevel.GetTopLevel(control) as IDialogInstance;

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e is { Key: Key.Escape, Handled: false } && !Options.PreventDismissOnEscape)
        {
            e.Handled = true;
            _ = CancelAsync();
        }
    }

    private StackPanel? CreateFooter(Control view, DialogOptions options)
    {
        if (options.PrimaryAction is null && options.SecondaryAction is null)
        {
            return null;
        }

        var footer = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8.0,
            Margin = new(20.0, 0.0, 20.0, 20.0)
        };

        if (options.SecondaryAction is { } secondaryText)
        {
            var secondary = new Button
            {
                Content = secondaryText,
                IsCancel = true,
                IsDefault = options.DefaultButton == DialogDefaultButton.Secondary
            };
            secondary.Click += (_, _) => _ = CancelAsync();
            footer.Children.Add(secondary);
        }

        if (options.PrimaryAction is { } primaryText)
        {
            var primary = new Button
            {
                Content = primaryText,
                IsDefault = options.DefaultButton == DialogDefaultButton.Primary
            };
            primary.Classes.Add("accent");
            primary.Click += (_, _) => _ = CloseAsync(DialogResult.Ok(options.PrimaryValue is { } value
                ? value()
                : view.DataContext));
            footer.Children.Add(primary);
        }

        return footer;
    }

    #endregion
}
