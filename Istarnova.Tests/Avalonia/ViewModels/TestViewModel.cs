#region "Header"

// File: TestViewModel.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Avalonia.Dialogs;
using Istarnova.Avalonia.Notifications;
using Istarnova.Avalonia.ViewModels;
using Microsoft.Extensions.Logging.Abstractions;

#endregion

namespace Istarnova.Tests.Avalonia.ViewModels;

/// <summary>
///     A view model that hands its base's helpers to the tests.
/// </summary>
public sealed class TestViewModel(IDialogService dialogs, INotificationService notifications)
    : IstarnovaViewModelBase<TestViewModel>(dialogs, notifications, NullLogger<TestViewModel>.Instance)
{
    #region "Properties"

    protected override Func<Exception, string?>? ApplicationErrorMessage
        => exception => exception is TimeoutException ? "The server did not answer" : null;

    #endregion

    #region "Methods"

    public Task ConfirmDelete(Func<Task<bool>> delete, Func<Task> reload)
        => ConfirmDeleteAsync("Delete it?", "Delete", "Could not delete", delete, reload);

    public string Describe(Exception exception)
        => LogAndDescribeError(exception, "Something went wrong");

    #endregion
}
