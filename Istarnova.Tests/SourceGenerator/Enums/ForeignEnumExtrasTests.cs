#region "Header"

// File: ForeignEnumExtrasTests.cs
// Created 2026/12/26
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Net;
using System.Security.Authentication;
using Istarnova.SourceGenerator.Attributes.Common.Enums;
using Istarnova.Tests.SourceGenerator.Enums;
using NetEscapades.EnumGenerators;

#endregion

[assembly: EnumExtensions<HttpStatusCode>]
[assembly: EnumExtras<HttpStatusCode>]
[assembly: EnumExtensions<SslProtocols>(IsInternal = true)]
[assembly: EnumExtras<SslProtocols>]
[assembly: EnumExtensions<DateTimeKind>(ExtensionClassName = "KindHelpers", ExtensionClassNamespace = "Istarnova.Tests.SourceGenerator.Enums")]
[assembly: EnumExtras<DateTimeKind>(GenerateNavigation = false)]

namespace Istarnova.Tests.SourceGenerator.Enums;

public class ForeignEnumExtrasTests
{
    [Fact]
    public void TryGetByValue_ShouldReturnTheMember_WhenTheEnumHasAliases()
    {
        // Act
        var found = HttpStatusCodeExtensions.TryGetByValue(404, out var status);

        // Assert
        found.Should().BeTrue();
        status.Should().Be(HttpStatusCode.NotFound);
        HttpStatusCodeExtensions.TryGetByValue(299, out _).Should().BeFalse();
    }

    [Fact]
    public void GetDisplayName_ShouldBeTheMemberName_AndLeadBackToTheMember()
    {
        // Act
        var name = HttpStatusCode.Unauthorized.GetDisplayName();

        // Assert
        name.Should().Be(nameof(HttpStatusCode.Unauthorized));
        HttpStatusCodeExtensions.TryParseByDisplayName(name, out var status).Should().BeTrue();
        status.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public void GetFlags_ShouldSplitTheValue_WhenTheClassIsInternal()
    {
        // Act
        var flags = SslProtocolsExtensions.CombineFlags(SslProtocols.Tls12, SslProtocols.Tls13).GetFlags();

        // Assert
        flags.Should().Equal(SslProtocols.Tls12, SslProtocols.Tls13);
        typeof(SslProtocolsExtensions).IsPublic.Should().BeFalse();
    }

    [Fact]
    public void Generator_ShouldFollowTheClassNameAndTheOptions()
    {
        // Act & Assert
        KindHelpers.GetValuesDescending().Should().Equal(DateTimeKind.Local, DateTimeKind.Utc, DateTimeKind.Unspecified);
        typeof(KindHelpers).GetMethod("GetNext").Should().BeNull();
        typeof(HttpStatusCodeExtensions).GetMethod("GetNext").Should().NotBeNull();
    }

    [Fact]
    public void Generator_ShouldAcceptAnInternalEnum()
        => InternalEnum.First.GetNext().Should().Be(InternalEnum.Second);
}
