#region "Header"

// File: FontAwesomeIconTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Avalonia.Platform;
using Istarnova.Avalonia.Icons;
using Istarnova.Icons.FontAwesome;

#endregion

namespace Istarnova.Tests.Avalonia.Icons;

public sealed class FontAwesomeIconTests
{
    [Fact]
    public Task Icon_ShouldShowTheGlyphInTheShippedFont()
        => HeadlessSession.RunAsync(() =>
        {
            var icon = new FontAwesomeIcon { Icon = FontAwesomeIconsSolidChars.Play };

            icon.Text.Should().Be("\uf04b");
            icon.FontFamily.Should().Be(FontAwesomeIcon.Font);
            AssetLoader.Exists(new("avares://Istarnova.Avalonia/Assets/Fonts/fa-solid-900.ttf")).Should().BeTrue();
        });

    [Fact]
    public Task IconLabel_ShouldShowTheText_OnlyWhenThereIsOne()
        => HeadlessSession.RunAsync(() =>
        {
            var label = new IconLabel { Icon = FontAwesomeIconsSolidChars.Trash };
            var text = label.Children.OfType<TextBlock>().Single(child => child is not FontAwesomeIcon);

            text.IsVisible.Should().BeFalse();
            label.Text = "Delete";
            text.IsVisible.Should().BeTrue();
            text.Text.Should().Be("Delete");
        });
}
