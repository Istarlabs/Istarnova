#region "Header"

// File: HeadlessSession.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Headless;

#endregion

namespace Istarnova.Tests.Avalonia;

/// <summary>
///     Runs test code on the UI thread of one headless Avalonia application, started on first use. Stands in for
///     <c>Avalonia.Headless.XUnit</c>, which does not support xunit.v3 4 yet.
/// </summary>
public static class HeadlessSession
{
    #region "Fields"

    private static readonly Lazy<HeadlessUnitTestSession> Session =
        new(() => HeadlessUnitTestSession.StartNew(typeof(AvaloniaTestApp)));

    #endregion

    #region "Methods"

    /// <summary>
    ///     Runs <paramref name="test" /> on the UI thread and waits for it.
    /// </summary>
    public static Task RunAsync(Func<Task> test)
        => Session.Value.Dispatch(async () =>
        {
            await test();

            return true;
        }, TestContext.Current.CancellationToken);

    /// <summary>
    ///     Runs <paramref name="test" /> on the UI thread and waits for it.
    /// </summary>
    public static Task RunAsync(Action test)
        => Session.Value.Dispatch(test, TestContext.Current.CancellationToken);

    #endregion
}
