#region "Header"

// File: SavingDialogOptions.cs
// Created 2026/12/22
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Microsoft.FluentUI.AspNetCore.Components;

#endregion

namespace Istarnova.Blazor.FluentUI.Dialogs;

/// <summary>
///     Options of a dialog whose result is saved while it is still open; <see cref="SavingDialogService" /> closes it only
///     once <see cref="Save" /> has nothing to object.
/// </summary>
internal sealed class SavingDialogOptions : DialogOptions
{
    #region "Variables"

    private bool _isSaved;
    private Task<bool>? _saving;

    #endregion

    #region "Properties"

    /// <summary>
    ///     Why the last attempt failed, or <c>null</c>.
    /// </summary>
    public string? ErrorMessage { get; private set; }

    /// <summary>
    ///     Whether the dialog has a place for <see cref="ErrorMessage" /> on screen; without one <see cref="ReportError" /> does.
    /// </summary>
    public bool IsErrorVisible { get; set; }

    public bool IsSaving => _saving is { IsCompleted: false };

    /// <summary>
    ///     Tells the user why an attempt failed when the dialog cannot.
    /// </summary>
    public required Action<string> ReportError { get; init; }

    /// <summary>
    ///     Saves what the dialog returned. The text it returns says why that failed and keeps the dialog open; <c>null</c>
    ///     lets it close.
    /// </summary>
    public required Func<DialogResult, Task<string?>> Save { get; init; }

    #endregion

    #region "Methods"

    /// <summary>
    ///     Waits for a save the dialog was dismissed in the middle of, and saves now when nothing held the dialog back (an
    ///     application that registered FluentUI's own dialog service).
    /// </summary>
    public async Task CompleteAsync(DialogResult result)
    {
        if (_saving is { IsCompleted: false } saving)
        {
            await saving;
        }
        else if (!result.Cancelled && !_isSaved)
        {
            await TrySaveAsync(result);
        }
    }

    /// <returns>Whether the dialog may close.</returns>
    public Task<bool> TrySaveAsync(DialogResult result)
        => _saving = SaveCoreAsync(result);

    private async Task<bool> SaveCoreAsync(DialogResult result)
    {
        ErrorMessage = null;
        ErrorMessage = await Save(result);
        _isSaved = ErrorMessage is null;

        if (ErrorMessage is { } message && !IsErrorVisible)
        {
            ReportError(message);
        }

        return _isSaved;
    }

    #endregion
}
