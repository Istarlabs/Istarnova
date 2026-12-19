#region "Header"

// File: CrudDialogViewModelBase.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Linq.Expressions;
using System.Reflection;
using Avalonia.Controls;
using Istarnova.Avalonia.Dialogs;
using Istarnova.Avalonia.EfCore.Errors;
using Istarnova.Avalonia.Logging;
using Istarnova.Avalonia.Notifications;
using Istarnova.Avalonia.ViewModels;
using Istarnova.Dialogs;
using Istarnova.EfCore.Extensions;
using Istarnova.EfCore.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

#endregion

namespace Istarnova.Avalonia.EfCore.Crud;

/// <summary>
///     Creates, edits and deletes records through dialogs and the record's repository, the desktop counterpart of
///     <c>FluentDialogBaseComponent</c>: the dialog returns a <see cref="FluentDialogResult{T}" /> (or, from its footer's
///     primary button, the record or its <see cref="DialogViewModelBase{TContent}" />); this class persists it and reports
///     the outcome.
/// </summary>
/// <typeparam name="TViewModel">The derived view model, for the logger category.</typeparam>
/// <typeparam name="TDialogView">The dialog's view that edits one record.</typeparam>
/// <typeparam name="TRepository">The record's repository.</typeparam>
/// <typeparam name="TKey">The record's key type.</typeparam>
/// <typeparam name="TEntity">The record.</typeparam>
/// <param name="repository">The record's repository.</param>
/// <param name="dialogService">Opens dialogs over the active window.</param>
/// <param name="notificationService">Shows toasts.</param>
/// <param name="logger">The view model's logger.</param>
public abstract class CrudDialogViewModelBase<TViewModel, TDialogView, TRepository, TKey, TEntity>(
    TRepository repository,
    IDialogService dialogService,
    INotificationService notificationService,
    ILogger<TViewModel> logger) : IstarnovaViewModelBase<TViewModel>(dialogService, notificationService, logger)
    where TDialogView : Control, new()
    where TRepository : IRepository<TEntity, TKey>
    where TEntity : class, new()
{
    #region "Fields"

    /// <summary>
    ///     The property holding the record's key, by the convention <c>{TypeName}Id</c> and then <c>Id</c>, or <c>null</c>
    ///     when it follows neither.
    /// </summary>
    private static readonly PropertyInfo? KeyProperty =
        typeof(TEntity).GetProperty($"{typeof(TEntity).Name}Id") ?? typeof(TEntity).GetProperty("Id");

    #endregion

    #region "Properties"

    /// <summary>
    ///     The data layer's exceptions the user can act on (a record changed in the meantime), then none.
    /// </summary>
    protected override Func<Exception, string?>? ApplicationErrorMessage
        => DataError.Describe;

    /// <summary>
    ///     Height of the dialog, or <c>null</c> to fit its content.
    /// </summary>
    protected virtual double? DialogHeight => null;

    /// <summary>
    ///     The titles and toasts of the dialogs, naming the record.
    /// </summary>
    protected FluentDialogMessageDictionary DialogMessages { get; set; } = new(typeof(TEntity).Name);

    /// <summary>
    ///     Width of the dialog, or <c>null</c> to fit its content.
    /// </summary>
    protected virtual double? DialogWidth => null;

    /// <summary>
    ///     Called after a successful create, update or delete, to refresh what showed the record.
    /// </summary>
    protected Func<FluentDialogResult<TEntity>, Task>? OnActionExecuted { get; set; }

    /// <summary>
    ///     The record's repository.
    /// </summary>
    protected TRepository Repository { get; } = repository;

    #endregion

    #region "Methods"

    /// <summary>
    ///     Shows a confirmation dialog and deletes the record if confirmed.
    /// </summary>
    /// <param name="id">The record's key.</param>
    /// <param name="additionalWarning">What else goes with it, appended to the confirmation; none by default.</param>
    public async Task ConfirmDeleteAsync(TKey id, string? additionalWarning = null)
    {
        var result = await ShowConfirmationAsync(
            string.IsNullOrEmpty(additionalWarning)
                ? DialogMessages.DeleteConfirmMessage
                : $"{DialogMessages.DeleteConfirmMessage} {additionalWarning}",
            DialogResources.Delete,
            DialogResources.No,
            DialogMessages.DeleteTitle);

        if (result.Cancelled)
        {
            ShowWarning(DialogMessages.DeleteCancelledMessage);

            return;
        }

        try
        {
            if (!await Repository.DeleteByIdAsync(id))
            {
                ShowError(DialogMessages.DeleteErrorMessage);

                return;
            }
        }
        catch (Exception exception)
        {
            ShowError(LogAndDescribeError(exception, DialogMessages.DeleteErrorMessage));

            return;
        }

        ShowSuccess(DialogMessages.DeleteSuccessMessage);
        await RefreshAsync(new() { Result = FluentDialogResult.OkDelete });
    }

    /// <summary>
    ///     Opens a dialog for a new record, and creates it when the dialog confirms.
    /// </summary>
    public async Task OpenAddNewDialogAsync()
    {
        var entity = new TEntity();
        var result = await ShowNestedDialogAsync<TDialogView>(
            CreateDialogContent(entity),
            CreateDialogOptions(DialogMessages.AddNewTitle, DialogResources.Add));

        if (result.Cancelled)
        {
            ShowInfo(DialogMessages.AddNewCancelledMessage);

            return;
        }

        if (Interpret(result, FluentDialogResult.OkCreate) is not { Data: { } data } dialogResult)
        {
            return;
        }

        if (dialogResult.Result.IsOkCreate())
        {
            await SaveAsync(dialogResult, data, create: true);
        }
        else if (dialogResult.Result.IsErrorCreate())
        {
            ShowError(DialogMessages.AddNewErrorMessage);
        }
    }

    /// <summary>
    ///     Opens a dialog to update an existing record.
    /// </summary>
    /// <param name="id">The record's key.</param>
    /// <param name="configureQuery">Adds the <c>Include</c>s the dialog needs, when the repository can be queried.</param>
    public async Task OpenUpdateDialogAsync(TKey id, Func<IQueryable<TEntity>, IQueryable<TEntity>>? configureQuery = null)
    {
        TEntity? entity;

        try
        {
            entity = await LoadAsync(id, configureQuery);
        }
        catch (Exception exception)
        {
            ShowError(LogAndDescribeError(exception, DialogMessages.ItemNotFoundMessage));

            return;
        }

        if (entity is null)
        {
            ShowError(DialogMessages.ItemNotFoundMessage);

            return;
        }

        var result = await ShowNestedDialogAsync<TDialogView>(
            CreateDialogContent(entity),
            CreateDialogOptions(DialogMessages.EditTitle, DialogResources.Save));

        if (result.Cancelled)
        {
            ShowInfo(DialogMessages.EditCancelledMessage);

            return;
        }

        if (Interpret(result, FluentDialogResult.OkUpdate) is not { Data: { } data } dialogResult)
        {
            return;
        }

        if (dialogResult.Result.IsOkUpdate())
        {
            await SaveAsync(dialogResult, data, create: false);
        }
        else if (dialogResult.Result.IsOkCreate())
        {
            await SaveAsync(dialogResult, data, create: true);
        }
        else if (dialogResult.Result.IsErrorUpdate())
        {
            ShowError(DialogMessages.EditErrorMessage);
        }
    }

    /// <summary>
    ///     What the dialog's view gets as its data context: the record itself by default, or the dialog's view model.
    /// </summary>
    protected virtual object CreateDialogContent(TEntity entity)
        => entity;

    /// <summary>
    ///     Runs once the repository has created or updated the record, before the success message. An application overrides
    ///     it for what has to be written with the record's key (a related set the dialog collected).
    /// </summary>
    protected virtual Task OnEntitySavedAsync(TEntity entity)
        => Task.CompletedTask;

    /// <summary>
    ///     Reads the record's primary key.
    /// </summary>
    /// <returns>False when the record carries neither <c>{TypeName}Id</c> nor <c>Id</c> of <typeparamref name="TKey" />.</returns>
    protected static bool TryGetKey(TEntity entity, out TKey key)
    {
        if (KeyProperty?.GetValue(entity) is TKey found)
        {
            key = found;

            return true;
        }

        key = default!;

        return false;
    }

    /// <summary>
    ///     The dialog's answer as a result: a <see cref="FluentDialogResult{T}" /> as it came, the record or its dialog view
    ///     model (what the footer's primary button returns) as <paramref name="confirmed" />.
    /// </summary>
    internal static FluentDialogResult<TEntity>? Interpret(DialogResult result, FluentDialogResult confirmed)
        => result.Value switch
        {
            FluentDialogResult<TEntity> dialogResult => dialogResult,
            TEntity entity => new() { Result = confirmed, Data = entity },
            DialogViewModelBase<TEntity> viewModel => new() { Result = confirmed, Data = viewModel.Content },
            _ => null
        };

    private DialogOptions CreateDialogOptions(string title, string primaryLabel)
        => new()
        {
            Title = title,
            PrimaryAction = primaryLabel,
            SecondaryAction = DialogResources.Cancel,
            Width = DialogWidth,
            Height = DialogHeight
        };

    private async Task<TEntity?> LoadAsync(TKey id, Func<IQueryable<TEntity>, IQueryable<TEntity>>? configureQuery)
    {
        if (configureQuery is null || Repository is not IQueryableRepository<TEntity> queryableRepository)
        {
            return await Repository.GetAsync(id);
        }

        if (KeyProperty is null)
        {
            Logger.LogEntityKeyUnreadable(typeof(TEntity).Name);

            return null;
        }

        var (context, query) = queryableRepository.CreateQuery();

        using var _ = context;

        var parameter = Expression.Parameter(typeof(TEntity), "x");
        var equal = Expression.Equal(Expression.Property(parameter, KeyProperty), QueryValue.Captured(id));

        var filtered = configureQuery(query).Where(Expression.Lambda<Func<TEntity, bool>>(equal, parameter));

        return filtered is IAsyncEnumerable<TEntity> ? await filtered.FirstOrDefaultAsync() : filtered.FirstOrDefault();
    }

    private Task RefreshAsync(FluentDialogResult<TEntity> result)
        => OnActionExecuted?.Invoke(result) ?? Task.CompletedTask;

    private async Task SaveAsync(FluentDialogResult<TEntity> result, TEntity data, bool create)
    {
        var failure = create ? DialogMessages.AddNewErrorMessage : DialogMessages.EditErrorMessage;

        try
        {
            if (!await (create ? Repository.CreateAsync(data) : Repository.UpdateAsync(data)))
            {
                ShowError(failure);

                return;
            }

            await OnEntitySavedAsync(data);
        }
        catch (Exception exception)
        {
            ShowError(LogAndDescribeError(exception, failure));

            return;
        }

        ShowSuccess(create ? DialogMessages.AddNewSuccessMessage : DialogMessages.EditSuccessMessage);
        await RefreshAsync(result);
    }

    #endregion
}
