#region "Header"

// File: IRepositoryList.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections;
using System.ComponentModel;

#endregion

namespace Istarnova.Avalonia.EfCore.Grids;

/// <summary>
///     What <see cref="LocalizedSearchableDataGrid" /> binds to, without knowing the record type.
/// </summary>
public interface IRepositoryList : INotifyPropertyChanged
{
    #region "Properties"

    /// <summary>
    ///     Whether the repository can search, so a search box is offered.
    /// </summary>
    bool CanSearch { get; }

    /// <summary>
    ///     What the grid says while it has no rows: that nothing matched, or that there is nothing yet.
    /// </summary>
    string? EmptyStateMessage { get; }

    /// <summary>
    ///     What went wrong in the last load, or <see langword="null" />.
    /// </summary>
    string? ErrorMessage { get; }

    /// <summary>
    ///     Whether a load is running.
    /// </summary>
    bool IsLoading { get; }

    /// <summary>
    ///     The rows of the last load.
    /// </summary>
    IEnumerable Items { get; }

    /// <summary>
    ///     What the search box holds; setting it loads again.
    /// </summary>
    string SearchTerm { get; set; }

    #endregion

    #region "Methods"

    /// <summary>
    ///     Loads the rows again, for a caller that changed a record behind the list's back.
    /// </summary>
    Task RefreshAsync();

    #endregion
}
