#region "Header"

// File: LanguageOption.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Globalization;
using Istarnova.Resources;

#endregion

namespace Istarnova.Globalization;

/// <summary>
///     One entry of a language list in a settings dialog.
/// </summary>
/// <param name="Code">The culture name that <see cref="UiCulture.Apply" /> takes; <see langword="null" /> for the system's.</param>
/// <param name="Label">The name shown: a language in its own name ("Deutsch", "日本語"), so a user finds theirs in any.</param>
public sealed record LanguageOption(string? Code, string Label)
{
    #region "Methods"

    /// <summary>
    ///     The list for a settings dialog: "as the system" in the current language first, then every supported language
    ///     in its own name, in the order given.
    /// </summary>
    /// <param name="cultureNames">The languages the application is translated into, e.g. <c>en</c>, <c>de</c>.</param>
    public static IReadOnlyList<LanguageOption> List(params ReadOnlySpan<string> cultureNames)
    {
        var options = new List<LanguageOption>(cultureNames.Length + 1) { new(null, ComponentResources.LanguageSystem) };

        foreach (var name in cultureNames)
        {
            var culture = CultureInfo.GetCultureInfo(name);
            var nativeName = culture.NativeName;

            // NativeName is "français", "español": in a list a language starts with a capital, as "Deutsch" does.
            options.Add(new(culture.Name, culture.TextInfo.ToUpper(nativeName[0]) + nativeName[1..]));
        }

        return options;
    }

    /// <summary>
    ///     The entry of a list for a stored culture name; the first ("as the system") when nothing or an unknown name is
    ///     stored.
    /// </summary>
    /// <param name="options">The list, as <see cref="List" /> built it.</param>
    /// <param name="cultureName">The stored culture name.</param>
    public static LanguageOption Find(IReadOnlyList<LanguageOption> options, string? cultureName)
    {
        ArgumentNullException.ThrowIfNull(options);

        foreach (var option in options)
        {
            if (option.Code is { } code && string.Equals(code, cultureName, StringComparison.OrdinalIgnoreCase))
            {
                return option;
            }
        }

        return options[0];
    }

    #endregion
}
