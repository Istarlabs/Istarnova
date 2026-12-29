#region "Header"

// File: IBookRepository.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.EfCore.Repositories;
using Istarnova.SourceGenerator.Attributes.Controller;

#endregion

namespace Istarnova.Tests.SourceGenerator.Controller.Repositories;

/// <summary>
///     The contract of the library plus the shapes of method an application adds to it. In a namespace of its own, because
///     the controller has to find it there.
/// </summary>
[GenerateApiController]
public interface IBookRepository : IRepository<Book, int>
{
    #region "Methods"

    Task<int> CountByTitleAsync(string title, CancellationToken cancellationToken);

    int CountLoaded();

    Task<IReadOnlyList<Book>> GetAllSortedAsync(CancellationToken cancellationToken = default);

    Task<List<string>> GetTitlesAsync();

    Task MarkAsReadAsync(int id);

    Task<int> MergeAsync(Book source, Book target);

    Task<TResult> QueryAsync<TResult>(Func<Book, TResult> selector);

    Task<IEnumerable<Book>> SearchByTitleAsync(string title);

    #endregion
}
