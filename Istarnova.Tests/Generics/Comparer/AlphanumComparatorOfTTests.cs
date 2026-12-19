#region "Header"

// File: AlphanumComparatorOfTTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections;
using Istarnova.Generics.Comparer;

#endregion

namespace Istarnova.Tests.Generics.Comparer;

public sealed class AlphanumComparatorOfTTests
{
    private sealed record Row(string? Name);

    [Fact]
    public void Compare_ShouldOrderByTheKeyNaturally()
    {
        Row[] rows = [new("Episode 10"), new("Episode 2"), new(null)];

        Array.Sort(rows, AlphanumComparator.For<Row>(row => row.Name));

        rows.Select(row => row.Name).Should().Equal(null, "Episode 2", "Episode 10");
    }

    [Fact]
    public void Compare_ShouldWorkAsANonGenericComparer_ForADataGridColumn()
    {
        IComparer comparer = AlphanumComparator.For<Row>(row => row.Name);

        comparer.Compare(new Row("b2"), new Row("b10")).Should().BeNegative();
        comparer.Compare("not a row", new Row("a")).Should().BeNegative();
        comparer.Compare(null, null).Should().Be(0);
    }
}
