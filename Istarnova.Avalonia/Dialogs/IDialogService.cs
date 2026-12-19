#region "Header"

// File: IDialogService.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Avalonia.Platform.Storage;

#endregion

namespace Istarnova.Avalonia.Dialogs;

/// <summary>
///     Opens dialogs over the application's active window, as FluentUI's <c>IDialogService</c>, so a view model never
///     touches a window; a test swaps it out.
/// </summary>
public interface IDialogService
{
    #region "Methods"

    /// <summary>
    ///     Opens <typeparamref name="TDialog" /> with <paramref name="content" /> as its data context and waits until it
    ///     closes. A <paramref name="content" /> that is an <see cref="IDialogContentComponent" /> (such as a
    ///     <see cref="DialogViewModelBase{TContent}" />) gets the open dialog first.
    /// </summary>
    /// <typeparam name="TDialog">The dialog's view.</typeparam>
    /// <param name="content">The dialog's view model.</param>
    /// <param name="options">Title, size and buttons.</param>
    /// <returns>How the dialog ended.</returns>
    Task<DialogResult> ShowDialogAsync<TDialog>(object content, DialogOptions? options = null)
        where TDialog : Control, new();

    /// <summary>
    ///     Asks a question. The buttons and the title are Yes, No and "Confirmation" in the current language unless given;
    ///     No is the default button, so Enter does not confirm by reflex.
    /// </summary>
    /// <param name="message">The question.</param>
    /// <param name="primaryText">The confirming button.</param>
    /// <param name="secondaryText">The declining button.</param>
    /// <param name="title">The window title.</param>
    /// <param name="checkBoxText">A check box under the question, such as "delete the files as well"; none when null.</param>
    /// <returns>Cancelled unless confirmed; with a check box, the value is whether it was ticked.</returns>
    Task<DialogResult> ShowConfirmationAsync(
        string message,
        string? primaryText = null,
        string? secondaryText = null,
        string? title = null,
        string? checkBoxText = null);

    /// <summary>
    ///     Shows an error with one OK button.
    /// </summary>
    Task<DialogResult> ShowErrorAsync(string message, string? title = null, string? primaryText = null);

    /// <summary>
    ///     Shows an information with one OK button.
    /// </summary>
    Task<DialogResult> ShowInfoAsync(string message, string? title = null, string? primaryText = null);

    /// <summary>
    ///     Shows a success with one OK button.
    /// </summary>
    Task<DialogResult> ShowSuccessAsync(string message, string? title = null, string? primaryText = null);

    /// <summary>
    ///     Shows a warning with one OK button.
    /// </summary>
    Task<DialogResult> ShowWarningAsync(string message, string? title = null, string? primaryText = null);

    /// <summary>
    ///     Asks for a text: a name, a list of addresses.
    /// </summary>
    /// <param name="title">The window title, which says what is asked for.</param>
    /// <param name="initialText">The text to start from; it is selected.</param>
    /// <param name="multiline">Whether the text has several lines; Enter then starts a new line.</param>
    /// <returns>The text; <see langword="null" /> when cancelled.</returns>
    Task<string?> ShowTextPromptAsync(string title, string initialText = "", bool multiline = false);

    /// <summary>
    ///     Lets the user pick files to open.
    /// </summary>
    /// <param name="title">The picker's title.</param>
    /// <param name="allowMultiple">Whether several files may be picked.</param>
    /// <param name="fileTypes">The file types offered; all files when null.</param>
    /// <returns>The local paths; empty when cancelled.</returns>
    Task<IReadOnlyList<string>> PickFilesToOpenAsync(
        string? title = null,
        bool allowMultiple = false,
        IReadOnlyList<FilePickerFileType>? fileTypes = null);

    /// <summary>
    ///     Lets the user pick where to save a file.
    /// </summary>
    /// <param name="title">The picker's title.</param>
    /// <param name="suggestedFileName">The file name offered.</param>
    /// <param name="fileTypes">The file types offered.</param>
    /// <returns>The local path; <see langword="null" /> when cancelled.</returns>
    Task<string?> PickFileToSaveAsync(
        string? title = null,
        string? suggestedFileName = null,
        IReadOnlyList<FilePickerFileType>? fileTypes = null);

    /// <summary>
    ///     Lets the user pick a folder.
    /// </summary>
    /// <returns>The local path; <see langword="null" /> when cancelled.</returns>
    Task<string?> PickFolderAsync(string? title = null);

    #endregion
}
