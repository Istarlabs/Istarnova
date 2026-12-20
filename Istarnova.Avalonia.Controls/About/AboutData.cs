#region "Header"

// File: AboutData.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Reflection;
using Avalonia.Media;

#endregion

namespace Istarnova.Avalonia.About;

/// <summary>
///     What the "About" page shows, the counterpart of KDE's <c>KAboutData</c> and of the page in our Godot apps.
/// </summary>
public sealed record AboutData
{
    #region "Properties"

    /// <summary>
    ///     The commit the build came from, or empty when the build did not record one.
    /// </summary>
    public string Commit { get; init; } = string.Empty;

    /// <summary>
    ///     The libraries the application is built on; <see cref="AboutComponent.Defaults" /> plus its own.
    /// </summary>
    public IReadOnlyList<AboutComponent> Components { get; init; } = AboutComponent.Defaults;

    /// <summary>
    ///     Who holds the copyright.
    /// </summary>
    public required string CopyrightHolder { get; init; }

    /// <summary>
    ///     The first year of the copyright; the notice runs to the current year.
    /// </summary>
    public required int FirstYear { get; init; }

    /// <summary>
    ///     The application's icon, or <see langword="null" />.
    /// </summary>
    public IImage? Icon { get; init; }

    /// <summary>
    ///     The licence by name ("MIT License").
    /// </summary>
    public required string Licence { get; init; }

    /// <summary>
    ///     Where the full licence text is.
    /// </summary>
    public required string LicenceUrl { get; init; }

    /// <summary>
    ///     The application's name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Where the source code is; a commit link is built from it.
    /// </summary>
    public required string RepositoryUrl { get; init; }

    /// <summary>
    ///     One line on what the application does.
    /// </summary>
    public string? Tagline { get; init; }

    /// <summary>
    ///     The version, without the commit.
    /// </summary>
    public string Version { get; init; } = "0.0.0";

    /// <summary>
    ///     The commit's page, or <see langword="null" /> without a commit.
    /// </summary>
    public string? CommitUrl
        => Commit.Length >= 7 ? $"{RepositoryUrl.TrimEnd('/')}/commit/{Commit}" : null;

    #endregion

    #region "Methods"

    /// <summary>
    ///     Version and commit read from the application's assembly: the informational version SourceLink writes as
    ///     <c>1.2.3+&lt;sha&gt;</c>.
    /// </summary>
    public AboutData WithBuildOf(Assembly assembly)
    {
        var information = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? Version;
        var parts = information.Split('+', 2);

        return this with { Version = parts[0], Commit = parts.Length > 1 ? parts[1] : string.Empty };
    }

    #endregion
}
