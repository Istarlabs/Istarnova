#region "Header"

// File: ViewDialogBody.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Layout;

#endregion

namespace Istarnova.Avalonia.Dialogs;

/// <summary>
///     The body of a dialog that shows something, as FluentUI's <c>ViewDialogBody</c>: title with icon, the content,
///     further <see cref="Actions" /> and Close.
/// </summary>
public sealed class ViewDialogBody : DialogBodyBase
{
    #region "Fields"

    /// <summary>
    ///     Buttons before Close, such as Edit.
    /// </summary>
    public static readonly StyledProperty<object?> ActionsProperty =
        AvaloniaProperty.Register<ViewDialogBody, object?>(nameof(Actions));

    /// <summary>
    ///     The Close button's text; "Close" in the current language when not set.
    /// </summary>
    public static readonly StyledProperty<string?> CloseTextProperty =
        AvaloniaProperty.Register<ViewDialogBody, string?>(nameof(CloseText));

    private Button? _close;

    #endregion

    #region "Properties"

    /// <summary>
    ///     Buttons before Close.
    /// </summary>
    public object? Actions
    {
        get => GetValue(ActionsProperty);
        set => SetValue(ActionsProperty, value);
    }

    /// <summary>
    ///     The Close button's text.
    /// </summary>
    public string? CloseText
    {
        get => GetValue(CloseTextProperty);
        set => SetValue(CloseTextProperty, value);
    }

    #endregion

    #region "Methods"

    /// <inheritdoc />
    protected override Control CreateFooter()
    {
        var actions = new ContentPresenter();
        actions[!ContentPresenter.ContentProperty] = this[!ActionsProperty];

        _close = new() { IsCancel = true, IsDefault = true, Content = CloseText ?? DialogResources.Close };
        _close.Click += (_, _) => _ = Dialog()?.CloseAsync();

        return new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8.0,
            Margin = new(0.0, 16.0, 0.0, 0.0),
            Children = { actions, _close }
        };
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == CloseTextProperty && _close is not null)
        {
            _close.Content = CloseText ?? DialogResources.Close;
        }
    }

    #endregion
}
