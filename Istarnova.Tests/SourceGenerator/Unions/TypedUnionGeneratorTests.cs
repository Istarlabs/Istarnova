#region "Header"

// File: TypedUnionGeneratorTests.cs
// Created 2026/12/26
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Runtime.CompilerServices;

#endregion

namespace Istarnova.Tests.SourceGenerator.Unions;

public class TypedUnionGeneratorTests
{
    public static TheoryData<TypedNumber, BuiltInNumber> Numbers
        => new()
        {
            { 5, 5 },
            { 0, 0 },
            { true, true },
            { false, false },
            { new TypedNumber((bool?)null), new BuiltInNumber((bool?)null) },
            { "text", "text" },
            { new TypedNumber((string?)null), new BuiltInNumber((string?)null) },
            { default, default },
        };

    public static TheoryData<TypedOverlap, BuiltInOverlap> Overlaps
        => new()
        {
            { new TypedOverlap(5), new BuiltInOverlap(5) },
            { new TypedOverlap((IFormattable)5), new BuiltInOverlap((IFormattable)5) },
            { new TypedOverlap(1.5m), new BuiltInOverlap(1.5m) },
            { DayOfWeek.Friday, DayOfWeek.Friday },
            { new TypedOverlap((IFormattable)DayOfWeek.Friday), new BuiltInOverlap((IFormattable)DayOfWeek.Friday) },
            { default, default },
        };

    [Theory]
    [MemberData(nameof(Numbers))]
    public void Matching_ShouldAnswerLikeTheBuiltInUnion(TypedNumber typed, BuiltInNumber builtIn)
    {
        // Act
        var actual = typed switch { int number => $"int {number}", bool flag => $"bool {flag}", string text => $"string {text}", null => "null" };
        var expected = builtIn switch { int number => $"int {number}", bool flag => $"bool {flag}", string text => $"string {text}", null => "null" };

        // Assert
        actual.Should().Be(expected);
        typed.HasValue.Should().Be(builtIn is not null);
        typed.Value.Should().Be(builtIn.Value);
        ((IUnion)typed).Value.Should().Be(builtIn.Value);
    }

    [Theory]
    [MemberData(nameof(Overlaps))]
    public void Matching_ShouldAnswerLikeTheBuiltInUnion_WhenCasesOverlap(TypedOverlap typed, BuiltInOverlap builtIn)
    {
        // Act
        (bool, bool, bool) actual = (typed is IFormattable, typed is int, typed is DayOfWeek);
        (bool, bool, bool) expected = (builtIn is IFormattable, builtIn is int, builtIn is DayOfWeek);

        // Assert
        actual.Should().Be(expected);
        typed.Value.Should().Be(builtIn.Value);
    }

    [Fact]
    public void Matching_ShouldAnswerLikeTheBuiltInUnion_WhenACaseIsATypeParameter()
    {
        // Arrange
        var failure = new UnionFailure("no");

        // Act & Assert
        Describe<int>(5, 5).Should().Be("value 5");
        Describe<string>("text", "text").Should().Be("value text");
        Describe<int>(failure, failure).Should().Be("failure no");
        Describe<int?>(new TypedOutcome<int?>((int?)null), new BuiltInOutcome<int?>((int?)null)).Should().Be("null");
        Describe<string>(default, default).Should().Be("null");
        Describe<object>(new TypedOutcome<object>((object)failure), new BuiltInOutcome<object>((object)failure)).Should().Be("failure no");
    }

    [Fact]
    public void Matching_ShouldNotAllocate_WhenACaseIsAValueType()
    {
        // Arrange
        Sum(1);
        var before = GC.GetAllocatedBytesForCurrentThread();

        // Act
        var sum = Sum(1000);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        // Assert
        sum.Should().Be(999_000L);
        allocated.Should().Be(0L);
    }

    [Fact]
    public void Generator_ShouldCompleteAUnionInsideAGenericType()
    {
        // Arrange
        var id = Guid.NewGuid();
        UnionHost<long>.Entry key = 7L;
        UnionHost<long>.Entry pair = (1, "right");
        UnionHost<long>.Entry guid = id;
        UnionHost<long>.Entry names = new List<string?> { null };

        // Act & Assert
        (key is 7L).Should().BeTrue();
        (pair is ValueTuple<int, string> { Item2: "right" }).Should().BeTrue();
        (guid is Guid found && found == id).Should().BeTrue();
        (names is List<string?> { Count: 1 }).Should().BeTrue();
        (names is Guid).Should().BeFalse();
    }

    [Fact]
    public void Equals_ShouldCompareTheContent_WhenTheUnionIsARecord()
    {
        new TypedOverlap(5).Should().Be(new TypedOverlap(5));
        new TypedOverlap(5).Should().NotBe(new TypedOverlap(6));
    }

    private static string Describe<T>(TypedOutcome<T> typed, BuiltInOutcome<T> builtIn)
    {
        var actual = typed switch { UnionFailure failure => $"failure {failure.Message}", T value => $"value {value}", null => "null" };
        var expected = builtIn switch { UnionFailure failure => $"failure {failure.Message}", T value => $"value {value}", null => "null" };

        actual.Should().Be(expected);

        return actual;
    }

    private static long Sum(int rounds)
    {
        var sum = 0L;

        for (var i = 0; i < rounds; i++)
        {
            TypedNumber number = i;
            TypedOutcome<int> outcome = i;

            sum += number switch { int value => value, bool => 0, string => 0, null => 0 };
            sum += outcome switch { UnionFailure => 0, int value => value };
        }

        return sum;
    }
}
