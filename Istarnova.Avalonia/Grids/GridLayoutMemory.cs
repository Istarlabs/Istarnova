#region "Header"

// File: GridLayoutMemory.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Avalonia.Logging;
using Istarnova.IO.Settings;
using Microsoft.Extensions.Logging;

#endregion

namespace Istarnova.Avalonia.Grids;

/// <summary>
///     Remembers how the user arranged each grid across starts, the desktop counterpart of <c>GridPageMemory</c>: one
///     JSON file in the application's configuration folder, a layout per grid key. A
///     <see cref="LocalizedDataGrid" /> with a <see cref="LocalizedDataGrid.LayoutKey" /> recalls its layout when it
///     shows and remembers it when it goes.
/// </summary>
/// <param name="store">Where the layouts are kept.</param>
/// <param name="logger">Where a layout that could not be written is reported; nowhere when null.</param>
public sealed class GridLayoutMemory(JsonSettingsStore<GridLayouts> store, ILogger<GridLayoutMemory>? logger = null)
{
    #region "Fields"

    private readonly Lock _lock = new();

    private GridLayouts? _layouts;

    #endregion

    #region "Properties"

    /// <summary>
    ///     The memory the grids use when none is given them; <c>AddIstarnovaAvalonia</c> sets it.
    /// </summary>
    public static GridLayoutMemory? Shared { get; set; }

    #endregion

    #region "Methods"

    /// <summary>
    ///     The memory of an application, in <c>grids.json</c> in its configuration folder.
    /// </summary>
    public static GridLayoutMemory ForApplication(string applicationName, ILogger<GridLayoutMemory>? logger = null)
        => new(JsonSettingsStore<GridLayouts>.ForApplication(
            applicationName,
            GridLayoutJsonContext.Default.GridLayouts,
            "grids.json"), logger);

    /// <summary>
    ///     The layout remembered for a grid; null when there is none.
    /// </summary>
    public GridLayout? Recall(string gridKey)
    {
        lock (_lock)
        {
            return Layouts().Grids.GetValueOrDefault(gridKey);
        }
    }

    /// <summary>
    ///     Remembers a grid's layout and writes the file. A file that cannot be written is logged rather than thrown: the
    ///     layout is a convenience, and the one in memory still holds until the application ends.
    /// </summary>
    public void Remember(string gridKey, GridLayout layout)
    {
        lock (_lock)
        {
            var layouts = Layouts();
            layouts.Grids[gridKey] = layout;

            try
            {
                store.Save(layouts);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                logger?.LogGridLayoutNotSaved(exception, gridKey);
            }
        }
    }

    private GridLayouts Layouts()
        => _layouts ??= store.Load();

    #endregion
}
