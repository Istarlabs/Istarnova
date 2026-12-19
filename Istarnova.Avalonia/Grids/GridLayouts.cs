#region "Header"

// File: GridLayouts.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Avalonia.Grids;

/// <summary>
///     The content of the layouts file: every grid's layout by the grid's key.
/// </summary>
public sealed class GridLayouts
{
    #region "Properties"

    /// <summary>
    ///     The layouts by grid key.
    /// </summary>
    public Dictionary<string, GridLayout> Grids { get; set; } = [];

    #endregion
}
