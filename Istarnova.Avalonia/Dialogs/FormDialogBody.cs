#region "Header"

// File: FormDialogBody.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

#endregion

namespace Istarnova.Avalonia.Dialogs;

/// <summary>
///     The body of a dialog that edits something, as FluentUI's <c>FormDialogBody</c>: title with icon, the form, an
///     error line, and Save and Cancel. Save runs <see cref="SaveCommand" /> (bind <c>OnSave</c>'s counterpart, the view
///     model's save command), which closes the dialog itself:
///     <c>await Dialog.CloseAsync(FluentDialogResult&lt;T&gt;.OkUpdate(Content))</c>. Cancel closes it as cancelled.
/// </summary>
public sealed class FormDialogBody : DialogBodyBase
{
    #region "Fields"

    /// <summary>
    ///     Whether Save may be pressed: the form is complete.
    /// </summary>
    public static readonly StyledProperty<bool> CanSaveProperty =
        AvaloniaProperty.Register<FormDialogBody, bool>(nameof(CanSave), true);

    /// <summary>
    ///     The Cancel button's text; "Cancel" in the current language when not set.
    /// </summary>
    public static readonly StyledProperty<string?> CancelTextProperty =
        AvaloniaProperty.Register<FormDialogBody, string?>(nameof(CancelText));

    /// <summary>
    ///     What went wrong with the last save; shown over the buttons.
    /// </summary>
    public static readonly StyledProperty<string?> ErrorMessageProperty =
        AvaloniaProperty.Register<FormDialogBody, string?>(nameof(ErrorMessage));

    /// <summary>
    ///     Whether a save is running: a progress bar shows and the buttons wait.
    /// </summary>
    public static readonly StyledProperty<bool> IsBusyProperty =
        AvaloniaProperty.Register<FormDialogBody, bool>(nameof(IsBusy));

    /// <summary>
    ///     What Save runs.
    /// </summary>
    public static readonly StyledProperty<ICommand?> SaveCommandProperty =
        AvaloniaProperty.Register<FormDialogBody, ICommand?>(nameof(SaveCommand));

    /// <summary>
    ///     The Save button's text; "Save" in the current language when not set.
    /// </summary>
    public static readonly StyledProperty<string?> SaveTextProperty =
        AvaloniaProperty.Register<FormDialogBody, string?>(nameof(SaveText));

    private Button? _cancel;

    private TextBlock? _error;

    private Button? _save;

    #endregion

    #region "Properties"

    /// <summary>
    ///     Whether Save may be pressed.
    /// </summary>
    public bool CanSave
    {
        get => GetValue(CanSaveProperty);
        set => SetValue(CanSaveProperty, value);
    }

    /// <summary>
    ///     The Cancel button's text.
    /// </summary>
    public string? CancelText
    {
        get => GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    /// <summary>
    ///     What went wrong with the last save.
    /// </summary>
    public string? ErrorMessage
    {
        get => GetValue(ErrorMessageProperty);
        set => SetValue(ErrorMessageProperty, value);
    }

    /// <summary>
    ///     Whether a save is running.
    /// </summary>
    public bool IsBusy
    {
        get => GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, value);
    }

    /// <summary>
    ///     What Save runs.
    /// </summary>
    public ICommand? SaveCommand
    {
        get => GetValue(SaveCommandProperty);
        set => SetValue(SaveCommandProperty, value);
    }

    /// <summary>
    ///     The Save button's text.
    /// </summary>
    public string? SaveText
    {
        get => GetValue(SaveTextProperty);
        set => SetValue(SaveTextProperty, value);
    }

    #endregion

    #region "Methods"

    /// <inheritdoc />
    protected override Control CreateFooter()
    {
        _error = new()
        {
            TextWrapping = TextWrapping.Wrap,
            Foreground = Brushes.IndianRed,
            Margin = new(0.0, 0.0, 0.0, 8.0)
        };
        _error[!TextBlock.TextProperty] = this[!ErrorMessageProperty];

        var busy = new ProgressBar { IsIndeterminate = true, VerticalAlignment = VerticalAlignment.Center, Width = 120.0 };
        busy[!IsVisibleProperty] = this[!IsBusyProperty];

        _cancel = new() { IsCancel = true };
        _cancel.Click += (_, _) => _ = Dialog()?.CancelAsync();

        _save = new() { IsDefault = true, Classes = { "accent" } };
        _save[!Button.CommandProperty] = this[!SaveCommandProperty];

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8.0,
            Children = { _cancel, _save }
        };
        DockPanel.SetDock(_error, Dock.Top);
        DockPanel.SetDock(busy, Dock.Left);
        UpdateState();

        return new DockPanel { Margin = new(0.0, 16.0, 0.0, 0.0), Children = { _error, busy, buttons } };
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == CanSaveProperty || change.Property == IsBusyProperty ||
            change.Property == ErrorMessageProperty || change.Property == SaveTextProperty ||
            change.Property == CancelTextProperty)
        {
            UpdateState();
        }
    }

    private void UpdateState()
    {
        if (_save is null || _cancel is null || _error is null)
        {
            return;
        }

        _save.Content = SaveText ?? DialogResources.Save;
        _cancel.Content = CancelText ?? DialogResources.Cancel;
        _save.IsEnabled = CanSave && !IsBusy;
        _cancel.IsEnabled = !IsBusy;
        _error.IsVisible = !string.IsNullOrEmpty(ErrorMessage);
    }

    #endregion
}
