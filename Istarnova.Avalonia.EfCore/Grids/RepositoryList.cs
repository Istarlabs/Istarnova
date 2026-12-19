#region "Header"

// File: RepositoryList.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using Istarnova.Avalonia.EfCore.Errors;
using Istarnova.Avalonia.Logging;
using Istarnova.EfCore.Repositories;
using Istarnova.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

#endregion

namespace Istarnova.Avalonia.EfCore.Grids;

/// <summary>
///     The rows of a repository query, searched and ordered the way <c>LocalizedSearchableDataGrid</c> does it in Blazor:
///     what <see cref="LocalizedSearchableDataGrid" /> shows, and what a CRUD view model reloads after a change.
/// </summary>
/// <typeparam name="TEntity">The record.</typeparam>
/// <param name="repository">Where the rows come from; searching is offered when it is an <see cref="ISearchQueryableRepository{T}" />.</param>
/// <param name="logger">Logs a failed load; none by default.</param>
public sealed partial class RepositoryList<TEntity>(IQueryableRepository<TEntity> repository, ILogger? logger = null)
    : ObservableObject, IRepositoryList
    where TEntity : class
{
    #region "Fields"

    private readonly ILogger _logger = logger ?? NullLogger.Instance;

    private CancellationTokenSource? _running;

    private string _searchTerm = string.Empty;

    #endregion

    #region "Properties"

    /// <inheritdoc />
    public bool CanSearch
        => repository is ISearchQueryableRepository<TEntity>;

    /// <summary>
    ///     Ordering for the rows; the grid's own sort works on what was loaded.
    /// </summary>
    public Func<IQueryable<TEntity>, IQueryable<TEntity>>? DefaultOrder { get; set; }

    /// <summary>
    ///     Shown while there are no rows and nothing was typed; "No data" in the current language when not set.
    /// </summary>
    public string? EmptyMessage { get; set; }

    /// <inheritdoc />
    public string? EmptyStateMessage
        => SearchTerm.IsEmptyOrWhiteSpace() ? EmptyMessage : NoMatchMessage ?? EmptyMessage;

    /// <inheritdoc />
    [ObservableProperty]
    public partial string? ErrorMessage { get; private set; }

    /// <summary>
    ///     Shown when a load failed, unless the exception says something more specific; a generic text in the current
    ///     language when not set.
    /// </summary>
    public string? FailureMessage { get; set; }

    /// <inheritdoc />
    [ObservableProperty]
    public partial bool IsLoading { get; private set; }

    /// <summary>
    ///     The rows of the last load.
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<TEntity> Items { get; private set; } = [];

    /// <summary>
    ///     What the caller adds to every query: its own filter, and the includes its columns read.
    /// </summary>
    public Func<IQueryable<TEntity>, IQueryable<TEntity>>? Narrow { get; set; }

    /// <summary>
    ///     Shown when a search matched nothing; falls back to <see cref="EmptyMessage" />.
    /// </summary>
    public string? NoMatchMessage { get; set; }

    /// <inheritdoc />
    public string SearchTerm
    {
        get => _searchTerm;
        set
        {
            if (SetProperty(ref _searchTerm, value ?? string.Empty))
            {
                OnPropertyChanged(nameof(EmptyStateMessage));
                _ = RefreshAsync();
            }
        }
    }

    IEnumerable IRepositoryList.Items
        => Items;

    #endregion

    #region "Methods"

    /// <inheritdoc />
    public async Task RefreshAsync()
    {
        // A new load replaces the one in flight, as typing in the search box does on every key: the older one is
        // cancelled and its rows never land.
        var running = new CancellationTokenSource();
        var previous = Interlocked.Exchange(ref _running, running);

        if (previous is not null)
        {
            await previous.CancelAsync();
            previous.Dispose();
        }

        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var (context, source) = !SearchTerm.IsEmptyOrWhiteSpace() && repository is ISearchQueryableRepository<TEntity> searchable
                ? searchable.CreateSearchQuery(SearchTerm)
                : repository.CreateQuery();

            using var _ = context;

            var query = Narrow?.Invoke(source) ?? source;
            query = DefaultOrder?.Invoke(query) ?? query;

            // ponytail: loads the whole result, which the desktop grid virtualizes; page with Skip/Take when lists outgrow memory.
            query = query.AsNoTracking();

            // A repository may hand out an in-memory query, which has no asynchronous provider.
            Items = query is IAsyncEnumerable<TEntity>
                ? await query.ToListAsync(running.Token)
                : [.. query];
        }
        catch (OperationCanceledException) when (running.IsCancellationRequested)
        {
            // Replaced by a newer load, which carries the errors.
        }
        catch (Exception exception)
        {
            _logger.LogListLoadFailed(exception, typeof(TEntity).Name);
            ErrorMessage = DataError.Describe(exception) ?? FailureMessage ?? FluentLibraryResources.DataGrid_ErrorContent;
            Items = [];
        }
        finally
        {
            if (ReferenceEquals(_running, running))
            {
                IsLoading = false;
            }
        }
    }

    #endregion
}
