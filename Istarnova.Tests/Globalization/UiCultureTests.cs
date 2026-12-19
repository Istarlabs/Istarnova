#region "Header"

// File: UiCultureTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Globalization;
using Istarnova.Globalization;
using Istarnova.Tests.BlazorFluentUI;

#endregion

namespace Istarnova.Tests.Globalization;

public sealed class UiCultureTests
{
    [Fact]
    public void Apply_ShouldSetTheUiCulture_AndLeaveNumbersToTheSystem()
    {
        var previousDefault = CultureInfo.DefaultThreadCurrentUICulture;
        using var _ = new CultureScope("en");

        try
        {
            UiCulture.Apply("de").Should().BeTrue();

            CultureInfo.CurrentUICulture.Name.Should().Be("de");
            CultureInfo.DefaultThreadCurrentUICulture!.Name.Should().Be("de");
            CultureInfo.CurrentCulture.Name.Should().Be("en");
        }
        finally
        {
            CultureInfo.DefaultThreadCurrentUICulture = previousDefault;
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-a-language-at-all")]
    public void Apply_ShouldKeepTheSystemsLanguage_WhenThereIsNoneOrAnUnknownOne(string? name)
    {
        using var _ = new CultureScope("en");

        UiCulture.Apply(name).Should().BeFalse();
        CultureInfo.CurrentUICulture.Name.Should().Be("en");
    }
}
