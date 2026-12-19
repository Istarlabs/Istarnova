#region "Header"

// File: FontAwesomeIcon.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

#endregion

namespace Istarnova.Avalonia.Icons;

/// <summary>
///     A Font Awesome Free solid icon, by the same constants as in Blazor:
///     <c>&lt;icons:FontAwesomeIcon Icon="{x:Static fa:FontAwesomeIconsSolidChars.Play}" /&gt;</c>. It takes the text
///     colour, so it follows the theme and a disabled button.
/// </summary>
public sealed class FontAwesomeIcon : TextBlock
{
    #region "Fields"

    /// <summary>
    ///     The glyph, one of <c>Istarnova.Icons.FontAwesome.FontAwesomeIconsSolidChars</c>.
    /// </summary>
    public static readonly StyledProperty<string?> IconProperty =
        AvaloniaProperty.Register<FontAwesomeIcon, string?>(nameof(Icon));

    /// <summary>
    ///     The font that carries the glyphs, shipped in this package.
    /// </summary>
    public static readonly FontFamily Font = new("avares://Istarnova.Avalonia/Assets/Fonts#Font Awesome 6 Free");

    #endregion

    #region "Constructor"

    /// <summary>
    ///     Sets the icon font, a weight it has and a size that sits next to body text.
    /// </summary>
    public FontAwesomeIcon()
    {
        FontFamily = Font;
        FontWeight = FontWeight.Black;
        FontSize = 14.0;
        VerticalAlignment = VerticalAlignment.Center;
        TextAlignment = TextAlignment.Center;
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

    /// <inheritdoc />
    protected override Type StyleKeyOverride
        => typeof(TextBlock);

    #endregion

    #region "Methods"

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IconProperty)
        {
            Text = Icon;
        }
    }

    #endregion
}
