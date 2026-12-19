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
}
