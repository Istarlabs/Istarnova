#region "Header"

// File: RepositoryListTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Avalonia.EfCore.Grids;
using Istarnova.Tests.BlazorFluentUI;
using Microsoft.EntityFrameworkCore;

#endregion

namespace Istarnova.Tests.AvaloniaEfCore.Grids;

public sealed class RepositoryListTests
{
    private readonly BannerRepository _repository = new();

    [Fact]
    public async Task RefreshAsync_ShouldLoadNarrowedAndOrdered_AndReleaseTheContext()
    {
        _repository.Banners.Add(new() { BannerId = 3, Name = "Zhongli" });
        var list = new RepositoryList<Banner>(_repository)
        {
            Narrow = query => query.Where(banner => banner.BannerId > 1),
            DefaultOrder = query => query.OrderByDescending(banner => banner.Name)
        };

        await list.RefreshAsync();

        list.Items.Select(banner => banner.Name).Should().Equal("Zhongli", "Kaeya");
        list.IsLoading.Should().BeFalse();
        _repository.Disposed.Should().Be(1);
    }

    [Fact]
    public async Task SearchTerm_ShouldSearchThroughTheRepository_AndSayNothingMatched()
    {
        var list = new RepositoryList<Banner>(_repository) { EmptyMessage = "No banners", NoMatchMessage = "No match" };

        list.CanSearch.Should().BeTrue();
        list.EmptyStateMessage.Should().Be("No banners");

        list.SearchTerm = "Kae";
        await list.RefreshAsync();

        _repository.Calls.Should().Contain("search Kae");
        list.Items.Select(banner => banner.Name).Should().Equal("Kaeya");
        list.EmptyStateMessage.Should().Be("No match");
    }

    [Theory]
    [InlineData("de", true, "Dieser Eintrag wurde zwischenzeitlich")]
    [InlineData("en", false, "An error occurred while retrieving data.")]
    public async Task RefreshAsync_ShouldDescribeAFailure_AndShowNoRows(string language, bool concurrency, string expectedStart)
    {
        using var _ = new CultureScope(language);
        var list = new RepositoryList<Banner>(_repository);
        await list.RefreshAsync();
        _repository.Failure = concurrency ? new DbUpdateConcurrencyException() : new InvalidOperationException("down");

        await list.RefreshAsync();

        list.ErrorMessage.Should().StartWith(expectedStart);
        list.Items.Should().BeEmpty();
        list.IsLoading.Should().BeFalse();
    }
}
