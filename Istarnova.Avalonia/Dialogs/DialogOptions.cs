#region "Header"

// File: DialogOptions.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Avalonia.Dialogs;

/// <summary>
///     Title, size and buttons of a dialog window, as FluentUI's <c>DialogOptions</c>.
/// </summary>
public sealed class DialogOptions
{
    #region "Properties"

    /// <summary>
    ///     The window title.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    ///     The width in device-independent pixels; the content's own when not set.
    /// </summary>
    public double? Width { get; set; }

    /// <summary>
    ///     The height in device-independent pixels; the content's own when not set.
    /// </summary>
    public double? Height { get; set; }

    /// <summary>
    ///     Whether the user may resize the window.
    /// </summary>
    public bool CanResize { get; set; }

    /// <summary>
    ///     The text of a primary button in a footer the window adds. Leave it empty for a dialog that brings its own
    ///     footer, such as one built on <see cref="FormDialogBody" />. The button closes the dialog with its view model.
    /// </summary>
    public string? PrimaryAction { get; set; }

    /// <summary>
    ///     The text of a secondary button in the window's footer, which cancels.
    /// </summary>
    public string? SecondaryAction { get; set; }

    /// <summary>
    ///     Whether Escape leaves the dialog open.
    /// </summary>
    public bool PreventDismissOnEscape { get; set; }

    /// <summary>
    ///     What the primary button closes with, where it is not the view model; the ready-made dialogs use it.
    /// </summary>
    internal Func<object?>? PrimaryValue { get; set; }

    /// <summary>
    ///     Which footer button Enter presses.
    /// </summary>
    internal DialogDefaultButton DefaultButton { get; set; }

    #endregion
}
