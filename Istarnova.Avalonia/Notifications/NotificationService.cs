#region "Header"

// File: NotificationService.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Istarnova.Avalonia.Hosting;

#endregion

namespace Istarnova.Avalonia.Notifications;

/// <summary>
///     Shows toasts through Avalonia's <see cref="WindowNotificationManager" />, one per window, made when the window shows
///     its first toast.
/// </summary>
/// <param name="windowProvider">
///     The window toasts appear in; by default the active window of a desktop application, else its main window.
/// </param>
public sealed class NotificationService(Func<TopLevel?>? windowProvider = null) : INotificationService
{
    #region "Fields"

    private readonly ConditionalWeakTable<TopLevel, WindowNotificationManager> _managers = [];

    #endregion

    #region "Methods"

    /// <inheritdoc />
    public void Show(string title, string? message, NotificationType type, TimeSpan? lifetime = null)
    {
        if (Window() is not { } window)
        {
            return;
        }

        var manager = _managers.GetValue(window, topLevel => new(topLevel)
        {
            Position = NotificationPosition.BottomRight,
            MaxItems = 3
        });

        manager.Show(new Notification(title, message, type, lifetime));
    }

    private TopLevel? Window()
        => windowProvider is null
            ? ActiveWindow.Find()
            : windowProvider();

    #endregion
}
