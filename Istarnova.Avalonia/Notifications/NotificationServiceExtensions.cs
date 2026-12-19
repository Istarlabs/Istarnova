#region "Header"

// File: NotificationServiceExtensions.cs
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
///     The toasts by kind, with FluentUI's names: a message alone, or a title over a message.
/// </summary>
public static class NotificationServiceExtensions
{
    #region "Methods"

    extension(INotificationService service)
    {
        /// <summary>
        ///     Shows an error toast.
        /// </summary>
        public void ShowError(string message, string? title = null)
            => service.Show(title ?? message, title is null ? null : message, NotificationType.Error);

        /// <summary>
        ///     Shows an info toast.
        /// </summary>
        public void ShowInfo(string message, string? title = null)
            => service.Show(title ?? message, title is null ? null : message, NotificationType.Information);

        /// <summary>
        ///     Shows a success toast.
        /// </summary>
        public void ShowSuccess(string message, string? title = null)
            => service.Show(title ?? message, title is null ? null : message, NotificationType.Success);

        /// <summary>
        ///     Shows a warning toast.
        /// </summary>
        public void ShowWarning(string message, string? title = null)
            => service.Show(title ?? message, title is null ? null : message, NotificationType.Warning);
    }

    #endregion
}
