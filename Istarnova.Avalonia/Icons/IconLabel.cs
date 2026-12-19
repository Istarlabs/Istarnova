#region "Header"

// File: IconLabel.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

#endregion

namespace Istarnova.Avalonia.Icons;

/// <summary>
///     An icon and its text side by side, the content of a button:
///     <c>&lt;Button&gt;&lt;icons:IconLabel Icon="{x:Static fa:FontAwesomeIconsSolidChars.Play}" Text="Start" /&gt;&lt;/Button&gt;</c>.
///     Without a text only the icon shows.
/// </summary>
public sealed class IconLabel : StackPanel
{
    #region "Fields"

    /// <summary>
    ///     The glyph, one of <c>Istarnova.Icons.FontAwesome.FontAwesomeIconsSolidChars</c>.
    /// </summary>
    public static readonly StyledProperty<string?> IconProperty =
        FontAwesomeIcon.IconProperty.AddOwner<IconLabel>();

    /// <summary>
    ///     The text beside the icon.
    /// </summary>
    public static readonly StyledProperty<string?> TextProperty =
        TextBlock.TextProperty.AddOwner<IconLabel>();

    private readonly FontAwesomeIcon _icon = new();

    private readonly TextBlock _text = new() { VerticalAlignment = VerticalAlignment.Center };

    #endregion

    #region "Constructor"

    /// <summary>
    ///     Lays out the icon and the text.
    /// </summary>
    public IconLabel()
    {
        Orientation = Orientation.Horizontal;
        Spacing = 6.0;
        Children.Add(_icon);
        Children.Add(_text);
        _text.IsVisible = false;
    }

    #endregion

    #region "Properties"

    /// <summary>
    ///     The glyph.
    /// </summary>
    public string? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    ///     The text beside the icon.
    /// </summary>
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    #endregion

    #region "Methods"

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IconProperty)
        {
            _icon.Icon = Icon;
        }
        else if (change.Property == TextProperty)
        {
            _text.Text = Text;
            _text.IsVisible = !string.IsNullOrEmpty(Text);
        }
    }

    #endregion
}
