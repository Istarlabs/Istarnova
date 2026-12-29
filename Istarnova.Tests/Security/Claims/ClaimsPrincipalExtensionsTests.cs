#region "Header"

// File: ClaimsPrincipalExtensionsTests.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

using System.Security.Claims;
using Istarnova.Security.Claims;
using Istarnova.Tests.BlazorFluentUI;

namespace Istarnova.Tests.Security.Claims;

public class ClaimsPrincipalExtensionsTests
{
    #region "Methods"

    // An ISO date reads the same everywhere; with slashes, German takes the day first.
    [Theory]
    [InlineData("de-DE", "2026-02-01T10:00:00+00:00")]
    [InlineData("en-US", "02/01/2026 10:00:00 +00:00")]
    [InlineData("de-DE", "02/01/2026 10:00:00 +00:00")]
    public void GetExpiresAt_ShouldReadTheSameMoment_WhateverTheCulture(string culture, string claim)
    {
        using var scope = new CultureScope(culture);

        PrincipalWith(claim).GetExpiresAt().Should().Be(new DateTimeOffset(2026, 2, 1, 10, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public void GetExpiresAt_ShouldReturnNull_WhenTheClaimIsMissingOrNoDate()
    {
        new ClaimsPrincipal(new ClaimsIdentity()).GetExpiresAt().Should().BeNull();
        PrincipalWith("never").GetExpiresAt().Should().BeNull();
    }

    private static ClaimsPrincipal PrincipalWith(string expiration) =>
        new(new ClaimsIdentity([new Claim(ClaimTypes.Expiration, expiration)]));

    #endregion
}
