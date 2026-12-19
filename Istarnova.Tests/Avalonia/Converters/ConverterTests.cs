#region "Header"

// File: ConverterTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Globalization;
using Avalonia.Data;
using Avalonia.Input;
using Istarnova.Avalonia.Converters;
using Istarnova.Tests.BlazorFluentUI;

#endregion

namespace Istarnova.Tests.Avalonia.Converters;

public sealed class ConverterTests
{
    [Theory]
    [InlineData(DayOfWeek.Monday, "Monday", true)]
    [InlineData(DayOfWeek.Monday, "Tuesday", false)]
    [InlineData(DayOfWeek.Friday, DayOfWeek.Friday, true)]
    public void EnumToBoolean_ShouldCheckTheButtonOfTheBoundValue(DayOfWeek value, object parameter, bool expected)
        => EnumToBooleanConverter.Instance.Convert(value, typeof(bool), parameter, CultureInfo.InvariantCulture)
            .Should().Be(expected);

    [Fact]
    public void EnumToBoolean_ShouldSetTheValueOfTheCheckedButton_AndNothingForTheUnchecked()
    {
        var converter = EnumToBooleanConverter.Instance;

        converter.ConvertBack(true, typeof(DayOfWeek?), "Sunday", CultureInfo.InvariantCulture).Should().Be(DayOfWeek.Sunday);
        converter.ConvertBack(false, typeof(DayOfWeek), "Sunday", CultureInfo.InvariantCulture)
            .Should().BeSameAs(BindingOperations.DoNothing);
    }

    [Theory]
    [InlineData("en", "Ctrl+Shift+N")]
    [InlineData("de", "Strg+Umschalt+N")]
    [InlineData("fr", "Ctrl+Maj+N")]
    public void KeyGesture_ShouldNameTheModifiersInTheLanguage(string language, string expected)
    {
        using var _ = new CultureScope(language);

        LocalizedKeyGestureConverter.Format(new(Key.N, KeyModifiers.Control | KeyModifiers.Shift)).Should().Be(expected);
    }
}
