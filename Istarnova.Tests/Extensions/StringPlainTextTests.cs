#region "Header"

// File: StringPlainTextTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Extensions;

#endregion

namespace Istarnova.Tests.Extensions;

public sealed class StringPlainTextTests
{
    [Theory]
    [InlineData(null, "")]
    [InlineData("  ", "")]
    [InlineData("plain", "plain")]
    [InlineData("<p>One</p><p>Two</p>", "One\nTwo")]
    [InlineData("Line<br/>next<BR>last", "Line\nnext\nlast")]
    [InlineData("<b>Tom &amp; Jerry</b> &lt;3", "Tom & Jerry <3")]
    [InlineData("a   \t b", "a b")]
    [InlineData("<div>  spaced  </div>", "spaced")]
    [InlineData("<script>alert(1)</script>Text<style>p{}</style>", "Text")]
    [InlineData("Before<!-- note -->after", "Beforeafter")]
    public void ToPlainText_ShouldStripTagsAndKeepLines(string? html, string expected)
        => html.ToPlainText().Should().Be(expected);
}
