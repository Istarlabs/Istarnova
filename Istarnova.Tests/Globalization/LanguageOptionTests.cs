#region "Header"

// File: LanguageOptionTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Globalization;
using Istarnova.Tests.BlazorFluentUI;

#endregion

namespace Istarnova.Tests.Globalization;

public sealed class LanguageOptionTests
{
    [Theory]
    [InlineData("en", "As the system")]
    [InlineData("de", "Wie das System")]
    [InlineData("ja", "システムと同じ")]
    public void List_ShouldStartWithTheSystem_InTheCurrentLanguage(string language, string expected)
    {
        using var _ = new CultureScope(language);

        LanguageOption.List("en")[0].Should().Be(new LanguageOption(null, expected));
    }

    [Fact]
    public void List_ShouldNameEveryLanguageInItself_WithACapital()
    {
        using var _ = new CultureScope("en");

        LanguageOption.List("en", "de", "fr").Skip(1).Select(option => (option.Code, option.Label))
            .Should().Equal(("en", "English"), ("de", "Deutsch"), ("fr", "Français"));
    }

    [Theory]
    [InlineData("de", "de")]
    [InlineData("DE", "de")]
    [InlineData(null, null)]
    [InlineData("xx", null)]
    public void Find_ShouldFallBackToTheSystem(string? stored, string? expected)
    {
        var options = LanguageOption.List("en", "de");

        LanguageOption.Find(options, stored).Code.Should().Be(expected);
    }
}
