#region "Header"

// File: DialogViewModelBase.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using CommunityToolkit.Mvvm.ComponentModel;

#endregion

namespace Istarnova.Avalonia.Dialogs;

/// <summary>
///     The view model of a dialog, with the two members a FluentUI dialog component has: the model it edits as
///     <see cref="Content" /> and the open dialog as <see cref="Dialog" />. A save closes it the same way:
///     <c>await Dialog.CloseAsync(FluentDialogResult&lt;T&gt;.OkUpdate(Content))</c>.
/// </summary>
/// <typeparam name="TContent">The model the dialog edits or shows.</typeparam>
/// <param name="content">The model.</param>
public abstract class DialogViewModelBase<TContent>(TContent content) : ObservableObject, IDialogContentComponent
{
    #region "Properties"

    /// <summary>
    ///     The model the dialog edits or shows.
    /// </summary>
    public TContent Content { get; } = content;

    /// <inheritdoc />
    public IDialogInstance Dialog { get; set; } = null!;

    #endregion
}
