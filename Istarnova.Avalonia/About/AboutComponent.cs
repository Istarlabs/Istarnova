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
using CommunityToolkit.Mvvm.ComponentModel;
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
    ///     What every application on Istarnova.Avalonia is built on, Istarnova first: Istarnova, Avalonia,
    ///     CommunityToolkit.Mvvm, .NET and Font Awesome Free (whose licence asks for the attribution).
    /// </summary>
    public static IReadOnlyList<AboutComponent> Defaults { get; } =
    [
        Of("Istarnova", typeof(AboutComponent).Assembly, "GPL-3.0-or-later", "https://github.com/Istarlabs/Istarnova"),
        Of("Avalonia", typeof(Application).Assembly, "MIT", "https://avaloniaui.net"),
        Of("CommunityToolkit.Mvvm", typeof(ObservableObject).Assembly, "MIT", "https://github.com/CommunityToolkit/dotnet"),
        Of("Svg.Skia", typeof(Svg.Skia.SKSvg).Assembly, "MIT", "https://github.com/wieslawsoltes/Svg.Skia"),
        new(".NET", Environment.Version.ToString(3), "MIT", "https://dotnet.microsoft.com"),
        new("Font Awesome Free", "6", "CC BY 4.0 / SIL OFL 1.1", "https://fontawesome.com")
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
