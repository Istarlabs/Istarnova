#region "Header"

// File: BannerListViewModel.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Avalonia.Dialogs;
using Istarnova.Avalonia.EfCore.Crud;
using Istarnova.Avalonia.Notifications;
using Microsoft.Extensions.Logging.Abstractions;

#endregion

namespace Istarnova.Tests.AvaloniaEfCore.Crud;

/// <summary>
///     A list of banners, as an application writes one.
/// </summary>
public sealed class BannerListViewModel(BannerRepository repository, IDialogService dialogs, INotificationService notifications)
    : CrudViewModelBase<BannerListViewModel, Banner, int, BannerDialogView>(
        repository, dialogs, notifications, NullLogger<BannerListViewModel>.Instance)
{
    #region "Properties"

    protected override string EntityDisplayName => "Banner";

    #endregion

    #region "Methods"

    protected override IQueryable<Banner> ApplyDefaultOrdering(IQueryable<Banner> query)
        => query.OrderBy(banner => banner.Name);

    #endregion
}
