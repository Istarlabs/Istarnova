#region "Header"

// File: AppPaths.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.IO;

/// <summary>
///     Where a desktop application keeps its files, by the XDG base directory specification on Linux
///     (<c>$XDG_CONFIG_HOME</c>, <c>$XDG_DATA_HOME</c>, <c>$XDG_CACHE_HOME</c>, each with its default under the home
///     folder) and the matching profile folders elsewhere. Nothing is created here: the caller creates a folder when it
///     writes.
/// </summary>
public static class AppPaths
{
    #region "Methods"

    /// <summary>
    ///     The folder for an application's settings: <c>~/.config/{applicationName}</c> on Linux,
    ///     <c>%APPDATA%\{applicationName}</c> on Windows.
    /// </summary>
    /// <param name="applicationName">The application's folder name, usually its lower-case id.</param>
    public static string ConfigurationDirectory(string applicationName)
        => Path.Combine(BaseDirectory("XDG_CONFIG_HOME", Environment.SpecialFolder.ApplicationData, ".config"),
            CheckedName(applicationName));

    /// <summary>
    ///     The folder for an application's data that is not settings (a database, downloaded files):
    ///     <c>~/.local/share/{applicationName}</c> on Linux, <c>%LOCALAPPDATA%\{applicationName}</c> on Windows.
    /// </summary>
    /// <param name="applicationName">The application's folder name, usually its lower-case id.</param>
    public static string DataDirectory(string applicationName)
        => Path.Combine(BaseDirectory("XDG_DATA_HOME", Environment.SpecialFolder.LocalApplicationData, ".local/share"),
            CheckedName(applicationName));

    /// <summary>
    ///     The folder for what an application can rebuild (thumbnails, downloaded indexes):
    ///     <c>~/.cache/{applicationName}</c> on Linux, <c>%LOCALAPPDATA%\{applicationName}\Cache</c> on Windows.
    /// </summary>
    /// <param name="applicationName">The application's folder name, usually its lower-case id.</param>
    public static string CacheDirectory(string applicationName)
        => OperatingSystem.IsWindows()
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                CheckedName(applicationName), "Cache")
            : Path.Combine(BaseDirectory("XDG_CACHE_HOME", null, ".cache"), CheckedName(applicationName));

    /// <summary>
    ///     The XDG variable when it holds an absolute path (the specification says to ignore a relative one), else the
    ///     platform's profile folder, else the default under the home folder.
    /// </summary>
    private static string BaseDirectory(string variable, Environment.SpecialFolder? windowsFolder, string homeDefault)
    {
        if (OperatingSystem.IsWindows() && windowsFolder is { } folder)
        {
            return Environment.GetFolderPath(folder);
        }

        var configured = Environment.GetEnvironmentVariable(variable);

        return configured is { Length: > 0 } && Path.IsPathRooted(configured)
            ? configured
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), homeDefault);
    }

    private static string CheckedName(string applicationName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(applicationName);

        if (applicationName.IndexOfAny(['/', '\\']) >= 0 || applicationName is "." or "..")
        {
            throw new ArgumentException("An application name is one folder name.", nameof(applicationName));
        }

        return applicationName;
    }

    #endregion
}
