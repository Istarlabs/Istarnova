#region "Header"

// File: AboutComponent.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Reflection;
using Avalonia;
using Istarnova.Extensions;

#endregion

namespace Istarnova.Avalonia.About;

/// <summary>
///     A library the application is built on, as the "About" page lists it.
/// </summary>
/// <param name="Name">What the library is called.</param>
/// <param name="Version">Its version, or <see langword="null" /> where it has none worth showing.</param>
/// <param name="Licence">Its licence, by name ("MIT").</param>
/// <param name="Url">Where it lives.</param>
public sealed record AboutComponent(string Name, string? Version, string Licence, string Url)
{
    #region "Properties"

    /// <summary>
    ///     What every application with this page is built on: Istarnova, Avalonia and .NET. Istarnova.Avalonia's
    ///     <c>AboutComponent.DesktopDefaults</c> adds what that package brings along.
    /// </summary>
    public static IReadOnlyList<AboutComponent> Defaults { get; } =
    [
        Of("Istarnova", typeof(AboutComponent).Assembly, "GPL-3.0-or-later", "https://github.com/Istarlabs/Istarnova"),
        Of("Avalonia", typeof(Application).Assembly, "MIT", "https://avaloniaui.net"),
        new(".NET", Environment.Version.ToString(3), "MIT", "https://dotnet.microsoft.com")
    ];

    #endregion

    #region "Methods"

    /// <summary>
    ///     A library with the version of its loaded assembly.
    /// </summary>
    public static AboutComponent Of(string name, Assembly assembly, string licence, string url)
        => new(name, VersionOf(assembly), licence, url);

    /// <summary>
    ///     The version an assembly was built as, without the commit SourceLink appends ("1.2.3+abc" is "1.2.3").
    /// </summary>
    internal static string? VersionOf(Assembly assembly)
    {
        var information = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        return information.NotEmpty()
            ? information.Split('+')[0]
            : assembly.GetName().Version?.ToString(3);
    }

    #endregion
}
