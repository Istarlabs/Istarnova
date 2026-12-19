#region "Header"

// File: AvaloniaTestApp.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Themes.Fluent;

#endregion

namespace Istarnova.Tests.Avalonia;

/// <summary>
///     The application the headless tests run in: Fluent theme and the DataGrid's, as a real application has them, so
///     the controls get their templates.
/// </summary>
public sealed class AvaloniaTestApp : Application
{
    #region "Methods"

    /// <summary>
    ///     What <see cref="HeadlessSession" /> starts.
    /// </summary>
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<AvaloniaTestApp>()
            .UseHeadless(new() { UseHeadlessDrawing = true });

    /// <inheritdoc />
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        Styles.Add(new StyleInclude(new Uri("avares://Istarnova.Tests"))
        {
            Source = new Uri("avares://Avalonia.Controls.DataGrid/Themes/Fluent.xaml")
        });
    }

    #endregion
}
