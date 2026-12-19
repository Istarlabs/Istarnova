#region "Header"

// File: AppBuilderExtensions.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;

#endregion

namespace Istarnova.Avalonia.Hosting;

/// <summary>
///     Start-up of a desktop application.
/// </summary>
public static class AppBuilderExtensions
{
    #region "Methods"

    extension(AppBuilder builder)
    {
        /// <summary>
        ///     Runs on Wayland only, rendered by Skia with HarfBuzz text shaping: what
        ///     <c>UsePlatformDetect()</c> would pick on a Wayland desktop, without the X11 backend that
        ///     <c>Avalonia.Desktop</c> brings along.
        /// </summary>
        public AppBuilder UseWaylandOnly()
            => builder
                .UseWayland()
                .UseSkia()
                .UseHarfBuzz();
    }

    #endregion
}
