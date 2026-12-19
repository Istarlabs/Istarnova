#region "Header"

// File: TestDialogViewModel.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Avalonia.Dialogs;
using Istarnova.Dialogs;

#endregion

namespace Istarnova.Tests.Avalonia.Dialogs;

/// <summary>
///     A dialog's view model, saving the way a FluentUI dialog component does.
/// </summary>
public sealed class TestDialogViewModel(string content) : DialogViewModelBase<string>(content)
{
    #region "Methods"

    public Task SaveAsync()
        => Dialog.CloseAsync(FluentDialogResult<string>.OkUpdate(Content));

    #endregion
}
