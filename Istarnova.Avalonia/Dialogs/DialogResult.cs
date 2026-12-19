#region "Header"

// File: DialogResult.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Avalonia.Dialogs;

/// <summary>
///     How a dialog ended, as FluentUI's <c>DialogResult</c>: cancelled or not, and the value it closed with, typically a
///     <see cref="Istarnova.Dialogs.FluentDialogResult{TData}" />.
/// </summary>
/// <param name="Value">What the dialog closed with; <see langword="null" /> when cancelled.</param>
/// <param name="Cancelled">Whether the dialog was cancelled: Cancel, Escape or the window's close button.</param>
public sealed record DialogResult(object? Value, bool Cancelled)
{
    #region "Properties"

    /// <summary>
    ///     A dialog that was cancelled.
    /// </summary>
    public static DialogResult Cancel { get; } = new(null, Cancelled: true);

    #endregion

    #region "Methods"

    /// <summary>
    ///     A dialog that closed with <paramref name="value" />.
    /// </summary>
    public static DialogResult Ok(object? value = null)
        => new(value, Cancelled: false);

    /// <summary>
    ///     The value as <typeparamref name="T" />; the default when it is something else or there is none.
    /// </summary>
    public T? GetValue<T>()
        => Value is T value
            ? value
            : default;

    #endregion
}
