#region "Header"

// File: ByteUnitConverterDisplayTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Globalization;
using Istarnova.Units;

#endregion

namespace Istarnova.Tests.Units;

public sealed class ByteUnitConverterDisplayTests
{
    [Theory]
    [InlineData(0L, "0 B")]
    [InlineData(1023L, "1023 B")]
    [InlineData(1536L, "1.5 KiB")]
    [InlineData(9_233_237_104L, "8.6 GiB")]
    public void ToDisplayString_ShouldUseTheBestUnitAndAtMostTwoDecimals(long bytes, string expected)
        => new ByteUnitConverter(bytes).ToDisplayString(useBinaryUnits: true, CultureInfo.InvariantCulture)
            .Should().Be(expected);

    [Fact]
    public void ToDisplayString_ShouldWriteTheNumberInTheCulture()
        => new ByteUnitConverter(1536L).ToDisplayString(useBinaryUnits: true, CultureInfo.GetCultureInfo("de"))
            .Should().Be("1,5 KiB");

    [Fact]
    public void ToSpeedString_ShouldAppendPerSecond()
        => new ByteUnitConverter(2_097_152L).ToSpeedString(useBinaryUnits: true, CultureInfo.InvariantCulture)
            .Should().Be("2 MiB/s");
}
