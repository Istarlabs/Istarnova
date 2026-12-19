#region "Header"

// File: LocalizedKeyGestureConverter.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Input.Platform;

#endregion

namespace Istarnova.Avalonia.Converters;

/// <summary>
///     Shows a shortcut with the modifier keys named in the UI language: "Strg+N" rather than "Ctrl+N". Avalonia's own
///     names come from a <see cref="KeyGestureFormatInfo" /> every platform registers at start-up, after anything an
///     application could register; passing one as the format provider is the public way past it.
/// </summary>
public sealed class LocalizedKeyGestureConverter : IValueConverter
{
    #region "Properties"

    /// <summary>
    ///     The one instance, for <c>Converter="{x:Static ia:LocalizedKeyGestureConverter.Instance}"</c>.
    /// </summary>
    public static LocalizedKeyGestureConverter Instance { get; } = new();

    #endregion

    #region "Methods"

    /// <summary>
    ///     Writes <paramref name="gesture" /> with the modifier names of the current UI language.
    /// </summary>
    public static string Format(KeyGesture gesture)
        => gesture.ToString("p", new KeyGestureFormatInfo(
            new Dictionary<Key, string>(),
            meta: ComponentResources.KeyMeta,
            ctrl: ComponentResources.KeyCtrl,
            alt: ComponentResources.KeyAlt,
            shift: ComponentResources.KeyShift));

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is KeyGesture gesture
            ? Format(gesture)
            : null;

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();

    #endregion
}
