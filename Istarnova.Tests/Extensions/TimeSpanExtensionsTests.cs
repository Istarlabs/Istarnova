#region "Header"

// File: TimeSpanExtensionsTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Extensions;
using Istarnova.Tests.BlazorFluentUI;

#endregion

namespace Istarnova.Tests.Extensions;

public sealed class TimeSpanExtensionsTests
{
    [Theory]
    [InlineData(0L, "0m 0s")]
    [InlineData(75L, "1m 15s")]
    [InlineData(3_720L, "1h 2m")]
    [InlineData(187_200L, "2d 4h")]
    [InlineData(-5L, "0m 0s")]
    public void ToCompactString_ShouldShowTheTwoLargestUnits(long seconds, string expected)
    {
        using var _ = new CultureScope("en");

        TimeSpan.FromSeconds(seconds).ToCompactString().Should().Be(expected);
    }

    [Fact]
    public void ToCompactString_ShouldShowInfinity_FromTheGivenDuration()
    {
        using var _ = new CultureScope("en");
        var never = TimeSpan.FromDays(100);

        never.ToCompactString(infiniteFrom: never).Should().Be(TimeSpanExtensions.Infinity);
        (never - TimeSpan.FromSeconds(1)).ToCompactString(infiniteFrom: never).Should().Be("99d 23h");
    }

    [Theory]
    [InlineData("de", "2 T. 4 Std.")]
    [InlineData("ja-JP", "2日4時間")]
    [InlineData("tr", "2 g 4 sa")]
    public void ToCompactString_ShouldUseTheLanguage(string language, string expected)
    {
        using var _ = new CultureScope(language);

        TimeSpan.FromSeconds(187_200L).ToCompactString().Should().Be(expected);
    }
}
