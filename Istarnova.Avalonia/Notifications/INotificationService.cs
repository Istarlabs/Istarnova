#region "Header"

// File: INotificationService.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls.Notifications;

#endregion

namespace Istarnova.Avalonia.Notifications;

/// <summary>
///     Toasts in the corner of the active window, as FluentUI's <c>INotificationService</c>; the
///     <see cref="NotificationServiceExtensions" /> give it the same <c>ShowSuccess</c>/<c>ShowError</c>/... a component
///     has.
/// </summary>
public interface INotificationService
{
    #region "Methods"

    /// <summary>
    ///     Shows a toast.
    /// </summary>
    /// <param name="title">The first line.</param>
    /// <param name="message">More text under it; none when null.</param>
    /// <param name="type">Success, information, warning or error.</param>
    /// <param name="lifetime">How long it stays; Avalonia's default when null.</param>
    void Show(string title, string? message, NotificationType type, TimeSpan? lifetime = null);

    #endregion
}
