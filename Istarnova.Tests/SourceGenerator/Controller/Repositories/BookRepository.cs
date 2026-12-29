#region "Header"

// File: BookRepository.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Tests.SourceGenerator.Controller.Repositories;

/// <summary>
///     Keeps the books in memory.
/// </summary>
public sealed class BookRepository : IBookRepository
{
    #region "Properties"

    public List<Book> Books { get; } = [];

    public int Count
        => Books.Count;

    public CancellationToken LastCancellationToken { get; private set; }

    public Book? this[int id]
        => Books.Find(book => book.BookId == id);

    #endregion

    #region "Methods"

    public Task<int> CountByTitleAsync(string title, CancellationToken cancellationToken)
        => Task.FromResult(Books.Count(book => book.Title == title));

    public int CountLoaded()
        => Books.Count;

    public Task<bool> CreateAsync(Book item, CancellationToken cancellationToken = default)
    {
        if (Books.Exists(book => book.Title == item.Title))
        {
            return Task.FromResult(false);
        }

        item.BookId = Books.Count + 1;
        Books.Add(item);

        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(Book item, CancellationToken cancellationToken = default)
        => Task.FromResult(Books.Remove(item));

    public Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(Books.RemoveAll(book => book.BookId == id) > 0);

    public Task<List<Book>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        LastCancellationToken = cancellationToken;

        return Task.FromResult(Books);
    }

    public Task<IReadOnlyList<Book>> GetAllSortedAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Book>>([.. Books.OrderBy(book => book.Title)]);

    public Task<Book?> GetAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(this[id]);

    public Task<List<string>> GetTitlesAsync()
        => Task.FromResult(Books.ConvertAll(book => book.Title));

    public Task MarkAsReadAsync(int id)
        => Task.CompletedTask;

    public Task<int> MergeAsync(Book source, Book target)
        => throw new NotSupportedException();

    public Task<TResult> QueryAsync<TResult>(Func<Book, TResult> selector)
        => throw new NotSupportedException();

    public Task<IEnumerable<Book>> SearchByTitleAsync(string title)
        => Task.FromResult(Books.Where(book => book.Title.Contains(title, StringComparison.Ordinal)));

    public Task<bool> UpdateAsync(Book item, CancellationToken cancellationToken = default)
        => Task.FromResult(Books.Contains(item));

    #endregion
}
