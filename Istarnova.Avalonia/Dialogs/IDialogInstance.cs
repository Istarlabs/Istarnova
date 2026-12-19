#region "Header"

// File: IDialogInstance.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Avalonia.Dialogs;

/// <summary>
///     The open dialog, as FluentUI's <c>IDialogInstance</c>: what its view model closes it with.
/// </summary>
public interface IDialogInstance
{
    #region "Properties"

    /// <summary>
    ///     The options the dialog was opened with.
    /// </summary>
    DialogOptions Options { get; }

    /// <summary>
    ///     Completes when the dialog closes.
    /// </summary>
    Task<DialogResult> Result { get; }

    #endregion

    #region "Methods"

    /// <summary>
    ///     Closes the dialog as cancelled.
    /// </summary>
    Task CancelAsync();

    /// <summary>
    ///     Closes the dialog without a value.
    /// </summary>
    Task CloseAsync();

    /// <summary>
    ///     Closes the dialog with <paramref name="value" />, typically a
    ///     <see cref="Istarnova.Dialogs.FluentDialogResult{TData}" />.
    /// </summary>
    Task CloseAsync<TValue>(TValue value);

    /// <summary>
    ///     Closes the dialog with a result made elsewhere.
    /// </summary>
    Task CloseAsync(DialogResult result);

    #endregion
}
