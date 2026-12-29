#region "Header"

// File: GeneratorCachingTests.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

extern alias generator;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using ControllerSourceGenerator = generator::Istarnova.SourceGenerator.Controller.ControllerSourceGenerator;

#endregion

namespace Istarnova.Tests.SourceGenerator.Common;

/// <summary>
///     An IDE runs the generators after every key stroke. One that writes its output again although nothing it reads has changed
///     makes the compiler start over with it, and nothing but these tests says so: the generated code is right either way.
/// </summary>
public class GeneratorCachingTests
{
    #region "Constants"

    private const string OtherFile = "class Other;";

    /// <summary>
    ///     One target for every way into a generator.
    /// </summary>
    private const string Source =
        """
        using Istarnova.EfCore.Repositories;
        using Istarnova.SourceGenerator.Attributes.Common.Enums;
        using Istarnova.SourceGenerator.Attributes.Common.Unions;
        using Istarnova.SourceGenerator.Attributes.Controller;
        using Istarnova.SourceGenerator.Attributes.Data.Equatable;
        using Istarnova.SourceGenerator.Attributes.Data.FileExporter;
        using NetEscapades.EnumGenerators;

        [assembly: EnumExtensions<System.DayOfWeek>]
        [assembly: EnumExtras<System.DayOfWeek>]

        namespace Sample;

        [EnumExtensions, EnumExtras]
        public enum Color { Marker, Red }

        [AutoEquatable(KeyProperties = nameof(Marker))]
        public partial class Entity { public int Marker { get; set; } }

        [FileExportable]
        public class Row { public int Marker { get; set; } }

        [GenerateApiController]
        public interface IEntityRepository : IRepository<Entity, int>;

        [TypedUnion]
        public partial struct Union { public partial Union(int Marker); public partial Union(string text); }
        """;

    #endregion

    #region "Properties"

    /// <summary>
    ///     Every generator there is, so a new one is covered as soon as the sample has a target for it.
    /// </summary>
    public static TheoryData<string> Generators
        => [.. GeneratorTypes.Select(type => type.Name)];

    private static IEnumerable<Type> GeneratorTypes
        => typeof(ControllerSourceGenerator).Assembly.GetTypes().Where(type => type.GetCustomAttribute<GeneratorAttribute>() is not null);

    #endregion

    #region "Methods"

    [Theory]
    [MemberData(nameof(Generators))]
    public void Generator_ShouldKeepItsOutput_WhenAnotherFileChanges(string generatorName)
        => RunTwice(generatorName, Source, "class Other { int _field; }").Should().NotBeEmpty().And.OnlyContain(reason => IsKept(reason));

    [Theory]
    [MemberData(nameof(Generators))]
    public void Generator_ShouldKeepItsOutput_WhenItsTargetOnlyMoves(string generatorName)
        => RunTwice(generatorName, $"// A comment above it.\n{Source}", OtherFile).Should().NotBeEmpty().And.OnlyContain(reason => IsKept(reason));

    [Theory]
    [MemberData(nameof(Generators))]
    public void Generator_ShouldWriteItsOutputAgain_WhenItsTargetChanges(string generatorName)
        => RunTwice(generatorName, Source.Replace("Marker", "Renamed"), OtherFile).Should().Contain(IncrementalStepRunReason.Modified);

    private static bool IsKept(IncrementalStepRunReason reason)
        => reason is IncrementalStepRunReason.Cached or IncrementalStepRunReason.Unchanged;

    /// <summary>
    ///     Runs the generator over the sample and then over the edited files.
    /// </summary>
    /// <returns>What the second run did with each output.</returns>
    private static List<IncrementalStepRunReason> RunTwice(string generatorName, string editedSource, string editedOtherFile)
    {
        var options = new CSharpParseOptions(LanguageVersion.Preview);
        var source = CSharpSyntaxTree.ParseText(Source, options, "Source.cs");
        var otherFile = CSharpSyntaxTree.ParseText(OtherFile, options, "Other.cs");
        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));

        var compilation = CSharpCompilation.Create("Sample", [source, otherFile], references, new(OutputKind.DynamicallyLinkedLibrary));
        var edited = compilation
            .ReplaceSyntaxTree(source, editedSource == Source ? source : CSharpSyntaxTree.ParseText(editedSource, options, "Source.cs"))
            .ReplaceSyntaxTree(otherFile, editedOtherFile == OtherFile ? otherFile : CSharpSyntaxTree.ParseText(editedOtherFile, options, "Other.cs"));

        var generator = (IIncrementalGenerator)Activator.CreateInstance(GeneratorTypes.Single(type => type.Name == generatorName))!;
        var result = CSharpGeneratorDriver
            .Create([generator.AsSourceGenerator()], parseOptions: options, driverOptions: new(IncrementalGeneratorOutputKind.None, true))
            .RunGenerators(compilation)
            .RunGenerators(edited)
            .GetRunResult()
            .Results
            .Single();

        result.Exception.Should().BeNull();
        result.Diagnostics.Should().BeEmpty();

        return [.. result.TrackedOutputSteps.Values.SelectMany(steps => steps).SelectMany(step => step.Outputs).Select(output => output.Reason)];
    }

    #endregion
}
