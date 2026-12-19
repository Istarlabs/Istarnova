#region "Header"

// File: UiCulture.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Globalization;

#endregion

namespace Istarnova.Globalization;

/// <summary>
///     The language a desktop application shows, chosen by the user and stored in its settings. Applied once at start,
///     before the first window reads a resource: a text already read stays in the language it was read in.
/// </summary>
public static class UiCulture
{
    #region "Methods"

    /// <summary>
    ///     Shows the application in a language: the UI culture of this thread and of every thread started later. The
    ///     culture of numbers and dates stays the system's.
    /// </summary>
    /// <param name="cultureName">A culture name (<c>de</c>, <c>pt-PT</c>); null or empty keeps the system's language.</param>
    /// <returns>
    ///     Whether a language was applied; <see langword="false" /> for none, and for a name the system does not know,
    ///     which then keeps the system's language rather than failing at start.
    /// </returns>
    public static bool Apply(string? cultureName)
    {
        if (string.IsNullOrWhiteSpace(cultureName))
        {
            return false;
        }

        CultureInfo culture;

        try
        {
            culture = CultureInfo.GetCultureInfo(cultureName.Trim(), predefinedOnly: true);
        }
        catch (CultureNotFoundException)
        {
            return false;
        }

        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentUICulture = culture;

        return true;
    }

    #endregion
}
