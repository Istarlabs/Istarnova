#region "Header"

// File: CrudViewModelBase.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using CommunityToolkit.Mvvm.Input;
using Istarnova.Avalonia.Dialogs;
using Istarnova.Avalonia.EfCore.Grids;
using Istarnova.Avalonia.Logging;
using Istarnova.Avalonia.Notifications;
using Istarnova.Dialogs;
using Istarnova.EfCore.Repositories;
using Microsoft.Extensions.Logging;

#endregion

namespace Istarnova.Avalonia.EfCore.Crud;

/// <summary>
///     A list with create, edit and delete, the desktop counterpart of <c>CrudComponentBase</c>: <see cref="List" /> loads
///     and searches the records for a <see cref="LocalizedSearchableDataGrid" />, and is loaded again after a dialog changed
///     something.
/// </summary>
/// <typeparam name="TViewModel">The derived view model, for the logger category.</typeparam>
/// <typeparam name="TEntity">The record being managed.</typeparam>
/// <typeparam name="TKey">The record's key type.</typeparam>
/// <typeparam name="TDialogView">The dialog's view that creates and edits one record.</typeparam>
public abstract class CrudViewModelBase<TViewModel, TEntity, TKey, TDialogView>
    : CrudDialogViewModelBase<TViewModel, TDialogView, IRepository<TEntity, TKey>, TKey, TEntity>
    where TEntity : class, new()
    where TDialogView : Control, new()
{
    #region "Constructor"

    /// <summary>
    ///     Sets up the list over the repository; it loads on the first <see cref="RefreshListAsync" />.
    /// </summary>
    /// <param name="repository">The record's repository; it has to be queryable, as every list's is.</param>
    /// <param name="dialogService">Opens dialogs over the active window.</param>
    /// <param name="notificationService">Shows toasts.</param>
    /// <param name="logger">The view model's logger.</param>
    /// <exception cref="InvalidCastException">The repository cannot be queried, a wiring mistake.</exception>
    protected CrudViewModelBase(
        IRepository<TEntity, TKey> repository,
        IDialogService dialogService,
        INotificationService notificationService,
        ILogger<TViewModel> logger)
        : base(repository, dialogService, notificationService, logger)
    {
        List = new((IQueryableRepository<TEntity>)repository, logger) { DefaultOrder = ApplyDefaultOrdering };
        OnActionExecuted = OnDialogActionCompletedAsync;
        CreateCommand = new AsyncRelayCommand(OpenCreateDialogAsync);
        EditCommand = new AsyncRelayCommand<TEntity>(entity => entity is null ? Task.CompletedTask : OpenEditDialogAsync(entity));
        DeleteCommand = new AsyncRelayCommand<TEntity>(entity => entity is null ? Task.CompletedTask : DeleteEntityAsync(entity));
    }

    #endregion

    #region "Properties"

    /// <summary>
    ///     Opens the create dialog.
    /// </summary>
    public IAsyncRelayCommand CreateCommand { get; }

    /// <summary>
    ///     Deletes the record given as the parameter, after a confirmation.
    /// </summary>
    public IAsyncRelayCommand<TEntity> DeleteCommand { get; }

    /// <summary>
    ///     Opens the edit dialog for the record given as the parameter.
    /// </summary>
    public IAsyncRelayCommand<TEntity> EditCommand { get; }

    /// <summary>
    ///     The records, what <see cref="LocalizedSearchableDataGrid.Source" /> binds to.
    /// </summary>
    public RepositoryList<TEntity> List { get; }

    /// <summary>
    ///     What the record is called to a person ("Doctor"); it names the record in the dialogs and toasts.
    /// </summary>
    protected abstract string EntityDisplayName { get; }

    #endregion

    #region "Methods"

    /// <summary>
    ///     Orders the query. Override to customize.
    /// </summary>
    protected virtual IQueryable<TEntity> ApplyDefaultOrdering(IQueryable<TEntity> query)
        => query;

    /// <summary>
    ///     Deletes a record after a confirmation, naming <paramref name="additionalWarning" /> in it when one is given.
    /// </summary>
    protected virtual Task DeleteEntityAsync(TEntity entity, string? additionalWarning = null)
    {
        DialogMessages = new(EntityDisplayName);

        if (TryGetKey(entity, out var id))
        {
            return ConfirmDeleteAsync(id, additionalWarning);
        }

        Logger.LogEntityKeyUnreadable(typeof(TEntity).Name);

        return Task.CompletedTask;
    }

    /// <summary>
    ///     Called when a dialog action is completed; loads the list again by default.
    /// </summary>
    protected virtual Task OnDialogActionCompletedAsync(FluentDialogResult<TEntity> result)
        => RefreshListAsync();

    /// <summary>
    ///     Opens the create dialog.
    /// </summary>
    protected virtual Task OpenCreateDialogAsync()
    {
        DialogMessages = new(EntityDisplayName);

        return OpenAddNewDialogAsync();
    }

    /// <summary>
    ///     Opens the edit dialog, with an optional query configurator that adds the <c>Include</c>s the dialog needs:
    ///     <c>query => query.Include(x => x.Relation)</c>.
    /// </summary>
    protected virtual Task OpenEditDialogAsync(TEntity entity, Func<IQueryable<TEntity>, IQueryable<TEntity>>? configureQuery = null)
    {
        DialogMessages = new(EntityDisplayName);

        if (TryGetKey(entity, out var id))
        {
            return OpenUpdateDialogAsync(id, configureQuery);
        }

        Logger.LogEntityKeyUnreadable(typeof(TEntity).Name);

        return Task.CompletedTask;
    }

    /// <summary>
    ///     Loads the list again; the view calls it once on opening, and after a change made outside the dialogs.
    /// </summary>
    public Task RefreshListAsync()
        => List.RefreshAsync();

    #endregion
}
