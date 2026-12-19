#region "Header"

// File: ActiveWindow.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

#endregion

namespace Istarnova.Avalonia.Hosting;

/// <summary>
///     The window the user works in, which dialogs and toasts belong to.
/// </summary>
internal static class ActiveWindow
{
    #region "Methods"

    /// <summary>
    ///     The active window of a desktop application, else its main window; <see langword="null" /> outside one.
    /// </summary>
    public static Window? Find()
        => Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.Windows.LastOrDefault(window => window.IsActive) ?? desktop.MainWindow
            : null;

    #endregion
}
