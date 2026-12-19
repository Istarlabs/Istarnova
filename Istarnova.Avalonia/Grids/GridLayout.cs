#region "Header"

// File: GridLayout.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Avalonia.Grids;

/// <summary>
///     How the user arranged a grid, by column key: what is hidden, how wide, in which order, sorted by what.
/// </summary>
public sealed class GridLayout
{
    #region "Properties"

    /// <summary>
    ///     The keys of the hidden columns.
    /// </summary>
    public List<string> HiddenColumns { get; set; } = [];

    /// <summary>
    ///     The keys in the order the columns show.
    /// </summary>
    public List<string> Order { get; set; } = [];

    /// <summary>
    ///     Whether the sort is descending.
    /// </summary>
    public bool SortDescending { get; set; }

    /// <summary>
    ///     The key of the column the grid is sorted by; none when null.
    /// </summary>
    public string? SortColumn { get; set; }

    /// <summary>
    ///     The widths the user gave columns, in pixels.
    /// </summary>
    public Dictionary<string, double> Widths { get; set; } = [];

    #endregion
}
