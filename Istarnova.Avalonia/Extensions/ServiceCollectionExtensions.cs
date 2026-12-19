#region "Header"

// File: ServiceCollectionExtensions.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Avalonia.Dialogs;
using Istarnova.Avalonia.Grids;
using Istarnova.Avalonia.Notifications;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

#endregion

namespace Istarnova.Avalonia.Extensions;

/// <summary>
///     Registration of the desktop building blocks, as <c>AddIstarnovaFluentUI()</c> registers the Blazor ones.
/// </summary>
public static class ServiceCollectionExtensions
{
    #region "Methods"

    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Registers <see cref="IDialogService" />, <see cref="INotificationService" /> and, for the application named
        ///     <paramref name="applicationName" />, a <see cref="GridLayoutMemory" /> that every
        ///     <see cref="LocalizedDataGrid" /> uses as <see cref="GridLayoutMemory.Shared" />.
        /// </summary>
        /// <param name="applicationName">The application's folder name under the configuration folder.</param>
        public IServiceCollection AddIstarnovaAvalonia(string applicationName)
        {
            services.TryAddSingleton<IDialogService>(_ => new DialogService());
            services.TryAddSingleton<INotificationService>(_ => new NotificationService());
            // Made now rather than on first resolve: grids declared in XAML never resolve it, they read Shared.
            var memory = GridLayoutMemory.ForApplication(applicationName);
            GridLayoutMemory.Shared ??= memory;
            services.TryAddSingleton(memory);

            return services;
        }
    }

    #endregion
}
