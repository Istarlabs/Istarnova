#region "Header"

// File: DateFormatConverterTests.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

using System.Text.Json;
using Istarnova.Tests.BlazorFluentUI;
using Istarnova.Text.Json.Converter;

namespace Istarnova.Tests.Text.Json;

public class DateFormatConverterTests
{
    #region "Variables"

    private static readonly JsonSerializerOptions Options = new() { Converters = { new DateFormatConverter() } };

    #endregion

    #region "Methods"

    // Finnish separates the time with dots, the Thai calendar is 543 years ahead.
    [Theory]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    [InlineData("fi-FI")]
    [InlineData("th-TH")]
    public void Write_ShouldBeReadableAgain_WhateverTheCulture(string culture)
    {
        using var scope = new CultureScope(culture);
        var value = new DateTime(2026, 12, 29, 16, 44, 3);

        var json = JsonSerializer.Serialize(value, Options);

        json.Should().Be("\"29.12.2026 16:44:03\"");
        JsonSerializer.Deserialize<DateTime>(json, Options).Should().Be(value);
    }

    #endregion
}
