#region "Header"

// File: JsonSettingsStore.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Istarnova.Text.Json;

#endregion

namespace Istarnova.IO.Settings;

/// <summary>
///     A desktop application's settings as one JSON file. Loading never fails (a missing or broken file gives the
///     defaults), and saving replaces the file only once the new one is complete, so a crash while writing leaves the
///     old settings rather than half a file.
/// </summary>
/// <typeparam name="T">The settings; a new instance holds the defaults.</typeparam>
/// <param name="filePath">The file.</param>
/// <param name="typeInfo">The settings' type from the application's source-generated <c>JsonSerializerContext</c>.</param>
public sealed class JsonSettingsStore<T>(string filePath, JsonTypeInfo<T> typeInfo) where T : class, new()
{
    #region "Properties"

    /// <summary>
    ///     The settings file.
    /// </summary>
    public string FilePath { get; } = filePath;

    #endregion

    #region "Methods"

    /// <summary>
    ///     The store for <c>settings.json</c> (or <paramref name="fileName" />) in the application's configuration folder,
    ///     <c>~/.config/{applicationName}</c> on Linux.
    /// </summary>
    /// <param name="applicationName">The application's folder name, usually its lower-case id.</param>
    /// <param name="typeInfo">The settings' type from the application's source-generated <c>JsonSerializerContext</c>.</param>
    /// <param name="fileName">The file's name in that folder.</param>
    public static JsonSettingsStore<T> ForApplication(string applicationName, JsonTypeInfo<T> typeInfo,
        string fileName = "settings.json")
        => new(Path.Combine(AppPaths.ConfigurationDirectory(applicationName), fileName), typeInfo);

    /// <summary>
    ///     Reads the settings.
    /// </summary>
    /// <returns>The settings; the defaults when the file is missing or cannot be read.</returns>
    public T Load()
        => JsonHelper.TryDeserializeFile(FilePath, out var settings, typeInfo)
            ? settings
            : new T();

    /// <summary>
    ///     Writes the settings, creating the folder when needed and replacing the file only once the new one is complete.
    /// </summary>
    /// <param name="settings">The settings.</param>
    public void Save(T settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var temporaryPath = PrepareTemporaryFile();

        using (var stream = File.Create(temporaryPath))
        {
            JsonSerializer.Serialize(stream, settings, typeInfo);
        }

        File.Move(temporaryPath, FilePath, overwrite: true);
    }

    /// <summary>
    ///     As <see cref="Save" />, without blocking the caller while the file is written.
    /// </summary>
    /// <param name="settings">The settings.</param>
    /// <param name="cancellationToken">Cancels the write; the old file stays then.</param>
    public async Task SaveAsync(T settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var temporaryPath = PrepareTemporaryFile();

        await using (var stream = File.Create(temporaryPath))
        {
            await JsonSerializer.SerializeAsync(stream, settings, typeInfo, cancellationToken);
        }

        File.Move(temporaryPath, FilePath, overwrite: true);
    }

    private string PrepareTemporaryFile()
    {
        if (Path.GetDirectoryName(FilePath) is { Length: > 0 } directory)
        {
            Directory.CreateDirectory(directory);
        }

        return FilePath + ".tmp";
    }

    #endregion
}
