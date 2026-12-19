#region "Header"

// File: CrudDialogViewModelLong.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Istarnova.Avalonia.Dialogs;
using Istarnova.Avalonia.Notifications;
using Istarnova.EfCore.Repositories;
using Microsoft.Extensions.Logging;

#endregion

namespace Istarnova.Avalonia.EfCore.Crud;

/// <summary>
///     <see cref="CrudDialogViewModelBase{TViewModel,TDialogView,TRepository,TKey,TEntity}" /> for a record with a
///     <see cref="long" /> key, as <c>FluentCrudDialogLong</c> is in Blazor.
/// </summary>
public abstract class CrudDialogViewModelLong<TViewModel, TDialogView, TRepository, TEntity>(
    TRepository repository,
    IDialogService dialogService,
    INotificationService notificationService,
    ILogger<TViewModel> logger)
    : CrudDialogViewModelBase<TViewModel, TDialogView, TRepository, long, TEntity>(repository, dialogService, notificationService, logger)
    where TDialogView : Control, new()
    where TRepository : IRepository<TEntity, long>
    where TEntity : class, new();
