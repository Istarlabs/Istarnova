#region "Header"

// File: SavingDialogService.cs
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
///     FluentUI's dialog service, which saves the result of a dialog opened with <see cref="SavingDialogOptions" /> before it
///     closes the dialog, and leaves the dialog open when that fails.
/// </summary>
// A dialog instance closes itself through IDialogService and cannot be replaced (the interface has an internal member), so
// implementing the interface's CloseAsync again is the one place every dialog passes, whatever it calls to close.
internal sealed class SavingDialogService(IServiceProvider serviceProvider, IFluentLocalizer? localizer)
    : DialogService(serviceProvider, localizer), IDialogService
{
    #region "Methods"

    async Task IDialogService.CloseAsync(IDialogInstance dialog, DialogResult result)
    {
        if (!result.Cancelled && dialog.Options is SavingDialogOptions options)
        {
            // A completed result means Escape closed the dialog while it was saving; it is gone already.
            if (options.IsSaving || !await options.TrySaveAsync(result) || dialog.Result.IsCompleted)
            {
                return;
            }
        }

        await CloseAsync(dialog, result);
    }

    #endregion
}
