#region "Header"

// File: ColumnOption.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using CommunityToolkit.Mvvm.ComponentModel;

#endregion

namespace Istarnova.Avalonia.Grids;

/// <summary>
///     A column that can be hidden, for a settings page: a check box per column, bound to <see cref="IsVisible" />.
/// </summary>
/// <param name="key">The column's key.</param>
/// <param name="label">The column's header.</param>
/// <param name="isVisible">Whether it shows.</param>
public sealed partial class ColumnOption(string key, string label, bool isVisible) : ObservableObject
{
    #region "Properties"

    /// <summary>
    ///     Whether the column shows.
    /// </summary>
    [ObservableProperty]
    public partial bool IsVisible { get; set; } = isVisible;

    /// <summary>
    ///     The column's key, as <see cref="LocalizedDataGrid.ColumnKeyProperty" /> gives it.
    /// </summary>
    public string Key { get; } = key;

    /// <summary>
    ///     The column's header.
    /// </summary>
    public string Label { get; } = label;

    #endregion
}
