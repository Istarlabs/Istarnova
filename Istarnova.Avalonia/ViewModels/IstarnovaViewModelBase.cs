#region "Header"

// File: IstarnovaViewModelBase.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Istarnova.Avalonia.Dialogs;
using Istarnova.Avalonia.Logging;
using Istarnova.Avalonia.Notifications;
using Microsoft.Extensions.Logging;

#endregion

namespace Istarnova.Avalonia.ViewModels;

/// <summary>
///     The base of a view model, the desktop counterpart of <c>IstarnovaComponentBase</c>: the same services and the same
///     helpers for confirmations, dialogs, toasts and errors.
/// </summary>
/// <typeparam name="TViewModel">The derived view model, which names the logger's category.</typeparam>
/// <param name="dialogService">Opens dialogs over the active window.</param>
/// <param name="notificationService">Shows toasts.</param>
/// <param name="logger">The view model's logger.</param>
public abstract class IstarnovaViewModelBase<TViewModel>(
    IDialogService dialogService,
    INotificationService notificationService,
    ILogger<TViewModel> logger) : ObservableObject
{
    #region "Properties"

    /// <summary>
    ///     Opens dialogs over the active window.
    /// </summary>
    protected IDialogService DialogService { get; } = dialogService;

    /// <summary>
    ///     The view model's logger.
    /// </summary>
    protected ILogger<TViewModel> Logger { get; } = logger;

    /// <summary>
    ///     Shows toasts.
    /// </summary>
    protected INotificationService NotificationService { get; } = notificationService;

    /// <summary>
    ///     The application's own exceptions and the text to show for each; <see langword="null" /> for those it does not
    ///     know. Overridden once in the application's base class.
    /// </summary>
    protected virtual Func<Exception, string?>? ApplicationErrorMessage => null;

    #endregion

    #region "Methods"

    /// <summary>
    ///     Asks before removing a record, removes it, and reloads what showed it.
    /// </summary>
    /// <param name="message">The question, already formatted with whatever names the record.</param>
    /// <param name="title">Dialog title, and the confirming button's text unless one is given.</param>
    /// <param name="failureMessage">Shown when the delete returns false or throws.</param>
    /// <param name="deleteAsync">Removes the record; false means it did not go.</param>
    /// <param name="onDeletedAsync">Reloads the list, once the record is gone.</param>
    /// <param name="confirmText">The confirming button's text, where it is not the title.</param>
    protected async Task ConfirmDeleteAsync(
        string message,
        string title,
        string failureMessage,
        Func<Task<bool>> deleteAsync,
        Func<Task> onDeletedAsync,
        string? confirmText = null)
    {
        var result = await DialogService.ShowConfirmationAsync(message, confirmText ?? title, DialogResources.Cancel, title);

        if (!result.Cancelled)
        {
            await RemoveAsync(failureMessage, deleteAsync, onDeletedAsync);
        }
    }

    /// <summary>
    ///     Logs an exception and returns the localized text to show in place of it, for a dialog that shows the message in
    ///     its error line rather than as a toast.
    /// </summary>
    protected string LogAndDescribeError(Exception exception, string fallbackMessage)
    {
        Logger.LogViewModelFailure(exception, typeof(TViewModel).Name);

        return ApplicationErrorMessage?.Invoke(exception) ?? fallbackMessage;
    }

    /// <summary>
    ///     Logs an error and optionally shows it as a toast.
    /// </summary>
    protected void LogAndShowError(Exception exception, string userMessage, bool showToUser = true)
    {
        Logger.LogViewModelFailure(exception, typeof(TViewModel).Name);

        if (showToUser)
        {
            ShowError(userMessage);
        }
    }

    /// <summary>
    ///     Removes a record that was already confirmed and reloads what showed it.
    /// </summary>
    /// <param name="failureMessage">Shown when the delete returns false or throws.</param>
    /// <param name="deleteAsync">Removes the record; false means it did not go.</param>
    /// <param name="onDeletedAsync">Reloads the list, once the record is gone.</param>
    protected async Task RemoveAsync(string failureMessage, Func<Task<bool>> deleteAsync, Func<Task> onDeletedAsync)
    {
        try
        {
            if (await deleteAsync())
            {
                await onDeletedAsync();
            }
            else
            {
                ShowError(failureMessage);
            }
        }
        catch (Exception exception)
        {
            LogAndShowError(exception, failureMessage);
        }
    }

    /// <summary>
    ///     Shows a confirmation dialog; the buttons and the title are yes, no and "Confirmation" in the current language
    ///     unless the caller says otherwise.
    /// </summary>
    protected Task<DialogResult> ShowConfirmationAsync(
        string message,
        string? primaryText = null,
        string? secondaryText = null,
        string? title = null)
        => DialogService.ShowConfirmationAsync(message, primaryText, secondaryText, title);

    /// <summary>
    ///     Shows an error toast.
    /// </summary>
    protected void ShowError(string message, string? title = null)
        => NotificationService.ShowError(message, title);

    /// <summary>
    ///     Shows an info toast.
    /// </summary>
    protected void ShowInfo(string message, string? title = null)
        => NotificationService.ShowInfo(message, title);

    /// <summary>
    ///     Opens a dialog and waits for its result.
    /// </summary>
    /// <typeparam name="TDialog">The dialog's view.</typeparam>
    /// <param name="content">The dialog's view model.</param>
    /// <param name="options">Title, size and buttons.</param>
    /// <param name="onResult">What to do with the result before the caller continues.</param>
    /// <returns>The dialog's result, cancelled or not.</returns>
    protected async Task<DialogResult> ShowNestedDialogAsync<TDialog>(
        object content,
        DialogOptions? options = null,
        Func<DialogResult, Task>? onResult = null)
        where TDialog : Control, new()
    {
        var result = await DialogService.ShowDialogAsync<TDialog>(content, options);

        if (onResult is not null)
        {
            await onResult(result);
        }

        return result;
    }

    /// <summary>
    ///     Shows a success toast.
    /// </summary>
    protected void ShowSuccess(string message, string? title = null)
        => NotificationService.ShowSuccess(message, title);

    /// <summary>
    ///     Shows a warning toast.
    /// </summary>
    protected void ShowWarning(string message, string? title = null)
        => NotificationService.ShowWarning(message, title);

    #endregion
}
