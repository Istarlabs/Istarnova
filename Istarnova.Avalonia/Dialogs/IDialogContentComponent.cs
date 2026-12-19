#region "Header"

// File: IDialogContentComponent.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Avalonia.Dialogs;

/// <summary>
///     A dialog view model that is handed the open dialog, as a FluentUI dialog component gets its
///     <c>[CascadingParameter] IDialogInstance Dialog</c>. <see cref="DialogViewModelBase{TContent}" /> implements it.
/// </summary>
public interface IDialogContentComponent
{
    #region "Properties"

    /// <summary>
    ///     The open dialog; set by the <see cref="IDialogService" /> before the window shows.
    /// </summary>
    IDialogInstance Dialog { get; set; }

    #endregion
}
