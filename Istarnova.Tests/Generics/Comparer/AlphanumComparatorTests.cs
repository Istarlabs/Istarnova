#region "Header"

// File: AlphanumComparatorTests.cs
// Created 2026/12/16
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Generics.Comparer;

#endregion

namespace Istarnova.Tests.Generics.Comparer;

public class AlphanumComparatorTests
{
    #region "Methods"

    [Theory]
    [InlineData("file2", "file10", -1)]
    [InlineData("file10", "file2", 1)]
    [InlineData("file19", "file21", -1)]
    [InlineData("file10", "file10", 0)]
    [InlineData("file", "file1", -1)]
    [InlineData("a1b2", "a1b10", -1)]
    [InlineData("1a", "a1", -1)]
    [InlineData("", "", 0)]
    [InlineData("", "a", -1)]
    public void Compare_ShouldOrderNaturally(string first, string second, int expected)
    {
        AssertOrder(first, second, expected);
    }

    [Theory]
    [InlineData("file007", "file7", 0)]
    [InlineData("file007", "file8", -1)]
    [InlineData("file010", "file9", 1)]
    [InlineData("file000", "file0", 0)]
    [InlineData("file000", "file1", -1)]
    public void Compare_ShouldIgnoreLeadingZeros(string first, string second, int expected)
    {
        AssertOrder(first, second, expected);
    }

    [Theory]
    [InlineData("2147483647", "2147483648", -1)]
    [InlineData("99999999999999999999999999999999999998", "99999999999999999999999999999999999999", -1)]
    [InlineData("100000000000000000000000000000000000000", "99999999999999999999999999999999999999", 1)]
    public void Compare_ShouldOrderCorrectly_WhenNumbersExceedIntegerTypes(string first, string second, int expected)
    {
        AssertOrder(first, second, expected);
    }

    [Theory]
    [InlineData("第\uFF12話", "第\uFF11\uFF10話", -1)]
    [InlineData("第\uFF11\uFF10話", "第10話", 0)]
    [InlineData("第\uFF19話", "第10話", -1)]
    [InlineData("第1\uFF12話", "第\uFF113話", -1)]
    [InlineData("第\uFF10\uFF17話", "第7話", 0)]
    public void Compare_ShouldTreatFullWidthDigitsAsNumbers(string first, string second, int expected)
    {
        AssertOrder(first, second, expected);
    }

    [Theory]
    [InlineData(null, null, 0)]
    [InlineData(null, "a", -1)]
    public void Compare_ShouldSortNullFirst(string? first, string? second, int expected)
    {
        AssertOrder(first, second, expected);
    }

    private static void AssertOrder(string? first, string? second, int expected)
    {
        Math.Sign(AlphanumComparator.Instance.Compare(first, second)).Should().Be(expected);
        Math.Sign(AlphanumComparator.Instance.Compare(second, first)).Should().Be(-expected);
    }

    #endregion
}
