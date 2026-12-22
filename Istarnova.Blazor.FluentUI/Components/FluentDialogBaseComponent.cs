#region "Header"

// File: FluentDialogBaseComponent.cs
// Created 2026/10/23
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

using System.Linq.Expressions;
using System.Reflection;
using Istarnova.Blazor.FluentUI.Dialogs;
using Istarnova.Blazor.FluentUI.Models;
using Istarnova.Dialogs;
using Istarnova.Blazor.Logging;
using Istarnova.EfCore.Extensions;
using Istarnova.EfCore.Repositories;
using Istarnova.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;

namespace Istarnova.Blazor.FluentUI.Components;

/// <summary>
///     Base class for a page that creates, edits and deletes records through dialogs and the record's repository. The dialog
///     returns a <see cref="FluentDialogResult{T}" />; this class persists it before the dialog closes, and
///     leaves the dialog open with its input and the reason when that fails.
/// </summary>
/// <typeparam name="TComponent">The page itself, for the logger category.</typeparam>
/// <typeparam name="TDialogComponent">The dialog that edits one record.</typeparam>
/// <typeparam name="TRepository">The repository to inject.</typeparam>
/// <typeparam name="TKey">The record's key type.</typeparam>
/// <typeparam name="TEntity">The record.</typeparam>
public abstract class FluentDialogBaseComponent<TComponent, TDialogComponent, TRepository, TKey, TEntity>
    : IstarnovaComponentBase<TComponent>
    where TComponent : IComponent
    where TDialogComponent : ComponentBase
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
    ///     Height of the dialog, or <c>null</c> for the FluentUI default. FluentUI applies this as a fixed height, so a form
    ///     that can grow needs a scrolling body rather than a taller value.
    /// </summary>
    protected virtual string? DialogHeight => null;

    protected FluentDialogMessageDictionary DialogMessages { get; set; } = new(typeof(TEntity).Name);

    /// <summary>
    ///     Width of the dialog, or <c>null</c> for the FluentUI default.
    /// </summary>
    protected virtual string? DialogWidth => null;

    protected Type EntityType => typeof(TEntity);

    /// <summary>
    ///     Called after a successful create, update or delete, to refresh what showed the record.
    /// </summary>
    protected EventCallback<FluentDialogResult<TEntity>> OnActionExecuted { get; set; }

    [Inject]
    protected TRepository Repository { get; set; } = default!;

    #endregion

    #region "Methods"

    /// <summary>
    ///     Shows a confirmation dialog and deletes the record if confirmed.
    /// </summary>
    /// <param name="id">The record's key.</param>
    /// <param name="additionalWarning">What else goes with it, appended to the confirmation; none by default.</param>
    public async Task ConfirmDeleteAsync(TKey id, string? additionalWarning = null)
    {
        var result = await ShowNestedConfirmationAsync(
            string.IsNullOrEmpty(additionalWarning)
                ? DialogMessages.DeleteConfirmMessage
                : $"{DialogMessages.DeleteConfirmMessage} {additionalWarning}",
            DialogResources.Delete,
            DialogResources.No,
            DialogMessages.DeleteTitle);

        if (!result.Cancelled)
        {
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
            await RefreshAsync(new()
            {
                Result = FluentDialogResult.OkDelete,
            });
        }
        else
        {
            ShowWarning(DialogMessages.DeleteCancelledMessage);
        }
    }

    /// <summary>
    ///     Opens a dialog for a new record.
    /// </summary>
    public Task OpenAddNewDialogAsync()
        => EditInDialogAsync(
            new(),
            DialogMessages.AddNewTitle,
            DialogResources.Add,
            DialogMessages.AddNewErrorMessage,
            DialogMessages.AddNewCancelledMessage);

    /// <summary>
    ///     Opens a dialog to update an existing record.
    /// </summary>
    /// <param name="id">The record's key.</param>
    /// <param name="configureQuery">Adds the <c>Include</c>s the dialog needs, when the repository can be queried.</param>
    public async Task OpenUpdateDialogAsync(TKey id, Func<IQueryable<TEntity>, IQueryable<TEntity>>? configureQuery = null)
    {
        TEntity? entity = null;

        if (configureQuery is { } && Repository is IQueryableRepository<TEntity> queryableRepository)
        {
            var (context, query) = queryableRepository.CreateQuery();

            try
            {
                query = configureQuery(query);

                if (KeyProperty is null)
                {
                    Logger.LogComponentIdUnreadable(typeof(TEntity).Name);
                    ShowError(DialogMessages.ItemNotFoundMessage);

                    return;
                }

                var parameter = Expression.Parameter(typeof(TEntity), "x");
                var equal = Expression.Equal(Expression.Property(parameter, KeyProperty), QueryValue.Captured(id));
                var predicate = Expression.Lambda<Func<TEntity, bool>>(equal, parameter);

                entity = await query.Where(predicate).FirstOrDefaultAsync();
            }
            finally
            {
                context.Dispose();
            }
        }
        else
        {
            entity = await Repository.GetAsync(id);
        }

        if (entity is null)
        {
            ShowError(DialogMessages.ItemNotFoundMessage);

            return;
        }

        await EditInDialogAsync(
            entity,
            DialogMessages.EditTitle,
            DialogResources.Save,
            DialogMessages.EditErrorMessage,
            DialogMessages.EditCancelledMessage);
    }

    /// <summary>
    ///     Runs after an attempt to save that failed, while the dialog stays open. An application overrides it to drop what the
    ///     dialog handed over for <see cref="OnEntitySavedAsync" />; the dialog hands it over again with the next attempt.
    /// </summary>
    protected virtual Task OnEntitySaveFailedAsync(TEntity entity)
        => Task.CompletedTask;

    /// <summary>
    ///     Runs once the repository has created or updated the record, before the success message. An application overrides
    ///     it for what has to be written with the record's key (a related set the dialog collected).
    /// </summary>
    protected virtual Task OnEntitySavedAsync(TEntity entity)
        => Task.CompletedTask;

    /// <summary>
    ///     Reads the record's primary key.
    /// </summary>
    /// <returns>
    ///     False when the record carries neither <c>{TypeName}Id</c> nor <c>Id</c>, or the property is not of
    ///     <typeparamref name="TKey" />. Callers report that rather than acting on a default, which for a numeric key would
    ///     be a valid-looking 0.
    /// </returns>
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

    private async Task EditInDialogAsync(
        TEntity entity,
        string title,
        string primaryLabel,
        string errorMessage,
        string cancelledMessage)
    {
        FluentDialogResult<TEntity>? saved = null;
        var isCreated = false;

        var options = new SavingDialogOptions
        {
            Header = { Title = title },
            Footer =
            {
                PrimaryAction = { Label = primaryLabel },
                SecondaryAction = { Label = DialogResources.Cancel },
            },
            Width = DialogWidth,
            Height = DialogHeight,
            Save = SaveAsync,
            ReportError = message => ShowError(message),
        };

        var result = await ShowNestedDialogAsync<TDialogComponent>(entity, options);
        await options.CompleteAsync(result);

        if (saved is { })
        {
            ShowSuccess(isCreated ? DialogMessages.AddNewSuccessMessage : DialogMessages.EditSuccessMessage);
            await RefreshAsync(saved);
        }
        else if (result.Cancelled)
        {
            ShowInfo(cancelledMessage);

            // The record of an attempt whose follow-up failed is there, whether the dialog was cancelled or not.
            if (isCreated)
            {
                await RefreshAsync(FluentDialogResult<TEntity>.OkCreate(entity));
            }
        }
        else if (result.Value is FluentDialogResult<TEntity> { Result: var outcome }
                 && (outcome.IsErrorCreate() || outcome.IsErrorUpdate()))
        {
            ShowError(errorMessage);
        }

        async Task<string?> SaveAsync(DialogResult dialogResult)
        {
            if (dialogResult.Value is not FluentDialogResult<TEntity> { Data: { } data } confirmed
                || !(confirmed.Result.IsOkCreate() || confirmed.Result.IsOkUpdate()))
            {
                return null;
            }

            string failure;

            try
            {
                // A record whose follow-up failed exists already: the next attempt updates it.
                var isNew = confirmed.Result.IsOkCreate() && !isCreated;

                if (await (isNew ? Repository.CreateAsync(data) : Repository.UpdateAsync(data)))
                {
                    isCreated |= isNew;
                    await OnEntitySavedAsync(data);
                    saved = confirmed;

                    return null;
                }

                failure = errorMessage;
            }
            catch (Exception exception)
            {
                failure = LogAndDescribeError(exception, errorMessage);
            }

            await OnEntitySaveFailedAsync(data);

            return failure;
        }
    }

    private Task RefreshAsync(FluentDialogResult<TEntity>? data)
        => OnActionExecuted.HasDelegate && data is { } ? OnActionExecuted.InvokeAsync(data) : Task.CompletedTask;

    #endregion
}
