// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

using Istarnova.Collections.Generics;

namespace Istarnova.Tests.Collections.Generics;

public class CollectionExtensionsSortTests
{
    [Fact]
    public void SortAscending_ShouldPutTheSmallestFirst()
    {
        // Arrange
        List<double> numbers = [2.5, -1.0, 0.0];

        // Act
        numbers.SortAscending();

        // Assert
        numbers.Should().Equal(-1.0, 0.0, 2.5);
    }

    [Fact]
    public void SortDescending_ShouldPutTheLargestFirst()
    {
        // Arrange
        List<int> numbers = [3, 1, 2];

        // Act
        numbers.SortDescending();

        // Assert
        numbers.Should().Equal(3, 2, 1);
    }

    private static readonly string[] Episodes = ["Episode 10", "Episode 2", "Episode 1"];

    private sealed record Item(string Name, int Group);

    [Fact]
    public void OrderAlphanumeric_ShouldPutSmallerNumbersFirst()
    {
        Episodes.OrderAlphanumeric().Should().Equal("Episode 1", "Episode 2", "Episode 10");
        Episodes.OrderAlphanumericDescending().Should().Equal("Episode 10", "Episode 2", "Episode 1");
    }

    [Fact]
    public void OrderAlphanumericBy_ShouldSortByTheKey_AndThenAlphanumericByBreakTies()
    {
        Item[] items = [new("b10", 1), new("a", 2), new("b2", 1)];

        items.OrderAlphanumericBy(item => item.Name).Select(item => item.Name).Should().Equal("a", "b2", "b10");
        items.OrderAlphanumericByDescending(item => item.Name).Select(item => item.Name).Should().Equal("b10", "b2", "a");
        items.OrderBy(item => item.Group).ThenAlphanumericBy(item => item.Name).Select(item => item.Name)
            .Should().Equal("b2", "b10", "a");
    }

    [Fact]
    public void SortAlphanumeric_ShouldSortInPlace_ForListsArraysAndSpans()
    {
        List<string> list = [.. Episodes];
        string[] array = [.. Episodes];
        Span<string> span = [.. Episodes];

        list.SortAlphanumeric();
        array.SortAlphanumeric();
        span.SortAlphanumeric();

        list.Should().Equal("Episode 1", "Episode 2", "Episode 10");
        array.Should().Equal(list);
        span.ToArray().Should().Equal(list);
    }

    [Fact]
    public void SortAlphanumericBy_ShouldSortInPlace_ByTheKey()
    {
        List<Item> list = [new("b10", 1), new("a", 2), new("b2", 1)];
        Item[] array = [.. list];

        list.SortAlphanumericBy(item => item.Name);
        array.SortAlphanumericBy(item => item.Name);

        list.Select(item => item.Name).Should().Equal("a", "b2", "b10");
        array.Should().Equal(list);
    }
}
