#region "Header"

// File: DataError.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Microsoft.EntityFrameworkCore;

#endregion

namespace Istarnova.Avalonia.EfCore.Errors;

/// <summary>
///     The data layer's exceptions as text for a person, the desktop counterpart of <c>UserFacingError</c>.
/// </summary>
public static class DataError
{
    #region "Methods"

    /// <summary>
    ///     The text for a data layer exception the user can act on, or <see langword="null" /> for any other.
    /// </summary>
    public static string? Describe(Exception exception)
        => exception is DbUpdateConcurrencyException ? BlazorResources.ChangedInTheMeantime : null;

    #endregion
}
