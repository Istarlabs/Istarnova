#region "Header"

// File: LocalizedSearchableDataGridTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Istarnova.Avalonia.EfCore.Grids;
using Istarnova.Tests.Avalonia;
using Istarnova.Tests.BlazorFluentUI;

#endregion

namespace Istarnova.Tests.AvaloniaEfCore.Grids;

public sealed class LocalizedSearchableDataGridTests
{
    [Fact]
    public Task Source_ShouldFillTheGrid_OfferTheSearch_AndShowAFailure()
        => HeadlessSession.RunAsync(async () =>
        {
            using var _ = new CultureScope("de");
            var repository = new BannerRepository();
            var list = new RepositoryList<Banner>(repository) { EmptyMessage = "Noch keine Banner" };
            var grid = new LocalizedSearchableDataGrid();
            var search = grid.GetLogicalDescendants().OfType<TextBox>().Single();
            var error = grid.GetLogicalDescendants().OfType<TextBlock>().Single(text => Equals(text.Foreground, Brushes.IndianRed));

            search.IsVisible.Should().BeFalse("there is nothing to search yet");
            grid.Source = list;
            await list.RefreshAsync();

            search.IsVisible.Should().BeTrue();
            search.PlaceholderText.Should().Be("Suchen…");
            grid.Grid.ItemsSource.Should().BeSameAs(list.Items);
            grid.Grid.EmptyMessage.Should().Be("Noch keine Banner");
            error.IsVisible.Should().BeFalse();

            repository.Failure = new InvalidOperationException("down");
            await list.RefreshAsync();

            error.IsVisible.Should().BeTrue();
            error.Text.Should().Be(list.ErrorMessage);
        });
}
