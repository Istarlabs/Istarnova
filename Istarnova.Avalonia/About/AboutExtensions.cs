#region "Header"

// File: AboutExtensions.cs
// Created 2026/12/20
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using CommunityToolkit.Mvvm.ComponentModel;
using Istarnova.Avalonia.Dialogs;

#endregion

namespace Istarnova.Avalonia.About;

/// <summary>
///     What the About page of Istarnova.Avalonia.Controls gains on the desktop: showing it as a dialog, and the libraries
///     this package brings along.
/// </summary>
public static class AboutExtensions
{
    extension(AboutView)
    {
        /// <summary>
        ///     The options to show the page as a dialog: its title and a close button.
        /// </summary>
        public static DialogOptions DialogOptions(AboutData data)
            => new()
            {
                Title = AboutView.Title(data),
                PrimaryAction = DialogResources.Close,
                Width = 520.0
            };
    }

    extension(AboutComponent)
    {
        /// <summary>
        ///     What every application on Istarnova.Avalonia is built on: <see cref="AboutComponent.Defaults" /> plus
        ///     CommunityToolkit.Mvvm, Svg.Skia and Font Awesome Free (whose licence asks for the attribution).
        /// </summary>
        public static IReadOnlyList<AboutComponent> DesktopDefaults
            => DesktopComponents;
    }

    private static readonly IReadOnlyList<AboutComponent> DesktopComponents =
    [
        .. AboutComponent.Defaults,
        AboutComponent.Of("CommunityToolkit.Mvvm", typeof(ObservableObject).Assembly, "MIT", "https://github.com/CommunityToolkit/dotnet"),
        AboutComponent.Of("Svg.Skia", typeof(Svg.Skia.SKSvg).Assembly, "MIT", "https://github.com/wieslawsoltes/Svg.Skia"),
        new("Font Awesome Free", "6", "CC BY 4.0 / SIL OFL 1.1", "https://fontawesome.com")
    ];
}
