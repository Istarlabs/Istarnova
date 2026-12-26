#region "Header"

// File: TypedUnionGenerator.cs
// Created 2026/12/26
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

#endregion

namespace Istarnova.SourceGenerator.Common.Unions;

/// <summary>
///     Incremental source generator that completes a partial struct marked with <c>[TypedUnion]</c> to a C# union: a field for every
///     case that is a value type, one for all reference types, and the <c>TryGetValue</c> methods the compiler matches with.
/// </summary>
[Generator]
public class TypedUnionGenerator : IIncrementalGenerator
{
    #region "Constants"

    private const string TypedUnionAttributeFullName =
        "Istarnova.SourceGenerator.Attributes.Common.Unions.TypedUnionAttribute";

    private const string NotNullWhenTrue = "[global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)] ";

    private static readonly DiagnosticDescriptor InvalidUnion = new(
        "ISTAR002",
        "Invalid typed union",
        "'{0}' cannot be a typed union: {1}",
        "Istarnova.TypedUnion",
        DiagnosticSeverity.Error,
        true);

    // The signature repeats what was written, tuple names included; the name escapes keywords.
    private static readonly SymbolDisplayFormat SignatureFormat = SymbolDisplayFormat.FullyQualifiedFormat
        .AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    // "x is (int, string) y" would be a positional pattern, "x is ValueTuple<int, string> y" is the type.
    private static readonly SymbolDisplayFormat TypeFormat = SignatureFormat
        .AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.ExpandValueTuple);

    private static readonly SymbolDisplayFormat NameFormat = SymbolDisplayFormat.MinimallyQualifiedFormat;

    #endregion

    #region "Methods"

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var unions = context.SyntaxProvider.ForAttributeWithMetadataName(
            TypedUnionAttributeFullName,
            static (node, _) => node is TypeDeclarationSyntax,
            static (ctx, _) => GetUnion(ctx));

        context.RegisterSourceOutput(unions, static (spc, union) =>
        {
            if (union.Problem is { } problem)
            {
                spc.ReportDiagnostic(Diagnostic.Create(InvalidUnion, union.Location, union.Name, problem));
                return;
            }

            spc.AddSource(union.HintName, union.Source);
        });
    }

    private static void AppendConstructor(StringBuilder sb, string indent, string typeName, UnionCase unionCase)
    {
        sb.AppendLine($"{indent}public partial {typeName}({unionCase.Signature})");
        sb.AppendLine($"{indent}{{");

        if (unionCase.Number == 0)
        {
            sb.AppendLine($"{indent}    _reference = {unionCase.ParameterName};");
        }
        else if (unionCase.CanBeNull)
        {
            sb.AppendLine($"{indent}    if ({unionCase.ParameterName} is {{ }} content)");
            sb.AppendLine($"{indent}    {{");
            sb.AppendLine($"{indent}        _case = {unionCase.Number};");
            sb.AppendLine($"{indent}        _value{unionCase.Number} = content;");
            sb.AppendLine($"{indent}    }}");
        }
        else
        {
            sb.AppendLine($"{indent}    _case = {unionCase.Number};");
            sb.AppendLine($"{indent}    _value{unionCase.Number} = {unionCase.ParameterName};");
        }

        sb.AppendLine($"{indent}}}");
        sb.AppendLine();
    }

    private static void AppendTryGetValue(StringBuilder sb, string indent, UnionCase unionCase, IReadOnlyList<UnionCase> cases, Compilation compilation)
    {
        var attribute = unionCase.IsPlainValueType ? string.Empty : NotNullWhenTrue;

        sb.AppendLine($"{indent}/// <summary>The content, if it is of this type.</summary>");
        sb.AppendLine($"{indent}public bool TryGetValue({attribute}out {unionCase.FieldType} value)");
        sb.AppendLine($"{indent}{{");

        if (unionCase.Number > 0)
        {
            AppendReturn(sb, indent, $"_case == {unionCase.Number}", $"_value{unionCase.Number}{(unionCase.IsPlainValueType ? string.Empty : "!")}");
        }

        // A union answers for what it holds, not for the constructor it came from: an int is also the IFormattable of another case.
        if (cases.Any(other => other.Number == 0 && (unionCase.Number == 0 || MayHold(unionCase, other, compilation))))
        {
            AppendReturn(sb, indent, $"_reference is {unionCase.TypeName} reference", "reference");
        }

        foreach (var other in cases.Where(other => other.Number > 0 && other.Number != unionCase.Number && MayHold(other, unionCase, compilation)))
        {
            // A value type never is a class: asking first keeps a type parameter from being boxed for the question.
            var guard = other.Type is ITypeParameterSymbol && IsOrdinaryClass(unionCase.Type) ? $" && !typeof({other.TypeName}).IsValueType" : string.Empty;

            AppendReturn(sb, indent, $"_case == {other.Number}{guard} && (object?)_value{other.Number} is {unionCase.TypeName} other{other.Number}",
                $"other{other.Number}");
        }

        sb.AppendLine($"{indent}    value = default;");
        sb.AppendLine($"{indent}    return false;");
        sb.AppendLine($"{indent}}}");
        sb.AppendLine();
    }

    private static void AppendReturn(StringBuilder sb, string indent, string condition, string value)
    {
        sb.AppendLine($"{indent}    if ({condition})");
        sb.AppendLine($"{indent}    {{");
        sb.AppendLine($"{indent}        value = {value};");
        sb.AppendLine($"{indent}        return true;");
        sb.AppendLine($"{indent}    }}");
        sb.AppendLine();
    }

    private static string GenerateSource(INamedTypeSymbol union, IReadOnlyList<UnionCase> cases, Compilation compilation)
    {
        var sb = new StringBuilder();
        var valueCases = cases.Where(c => c.Number > 0).ToList();
        var containingTypes = GetContainingTypes(union).Reverse().ToList();
        var indent = new string(' ', (containingTypes.Count + 1) * 4);
        var outerIndent = indent.Substring(4);

        sb.AppendLine("// <auto-generated />");
        sb.AppendLine("#nullable enable");
        sb.AppendLine("#pragma warning disable");
        sb.AppendLine();
        sb.AppendLine(GeneratedNamespace.Declaration(GeneratedNamespace.Of(union)));
        sb.AppendLine();

        for (var i = 0; i < containingTypes.Count; i++)
        {
            sb.AppendLine($"{new string(' ', i * 4)}partial {Keyword(containingTypes[i])} {containingTypes[i].ToDisplayString(NameFormat)}");
            sb.AppendLine($"{new string(' ', i * 4)}{{");
        }

        sb.AppendLine($"{outerIndent}[global::System.Runtime.CompilerServices.Union]");
        sb.AppendLine($"{outerIndent}partial {Keyword(union)} {DeclaredName(union)} : global::System.Runtime.CompilerServices.IUnion");
        sb.AppendLine($"{outerIndent}{{");

        if (valueCases.Count > 0)
        {
            sb.AppendLine($"{indent}private readonly byte _case;");
        }

        foreach (var unionCase in valueCases)
        {
            sb.AppendLine($"{indent}private readonly {unionCase.FieldType} _value{unionCase.Number};");
        }

        if (valueCases.Count < cases.Count)
        {
            sb.AppendLine($"{indent}private readonly object? _reference;");
        }

        sb.AppendLine();

        foreach (var unionCase in cases)
        {
            AppendConstructor(sb, indent, union.Name, unionCase);
        }

        var reference = valueCases.Count < cases.Count ? "_reference" : "null";
        var arms = string.Concat(valueCases.Select(c => $"{c.Number} => _value{c.Number}, "));

        sb.AppendLine($"{indent}/// <summary>The content as an object, which boxes a value type; a pattern (<c>is</c>, <c>switch</c>) does not.</summary>");
        sb.AppendLine($"{indent}public object? Value");
        sb.AppendLine($"{indent}    => {(valueCases.Count > 0 ? $"_case switch {{ {arms}_ => {reference} }}" : reference)};");
        sb.AppendLine();
        sb.AppendLine($"{indent}/// <summary>False for <c>default</c> and for a union made from null.</summary>");
        sb.AppendLine($"{indent}public bool HasValue");
        sb.AppendLine($"{indent}    => {string.Join(" || ", HasValueConditions(valueCases.Count, cases.Count))};");
        sb.AppendLine();

        foreach (var unionCase in cases)
        {
            AppendTryGetValue(sb, indent, unionCase, cases, compilation);
        }

        for (var i = containingTypes.Count; i >= 0; i--)
        {
            sb.AppendLine($"{new string(' ', i * 4)}}}");
        }

        return sb.ToString();
    }

    private static IEnumerable<string> HasValueConditions(int valueCases, int cases)
    {
        if (valueCases > 0)
        {
            yield return "_case != 0";
        }

        if (valueCases < cases)
        {
            yield return "_reference is not null";
        }
    }

    private static IEnumerable<INamedTypeSymbol> GetContainingTypes(INamedTypeSymbol type)
    {
        for (var outer = type.ContainingType; outer is { }; outer = outer.ContainingType)
        {
            yield return outer;
        }
    }

    private static string DeclaredName(INamedTypeSymbol type)
        => type.TypeParameters.Length == 0 ? type.Name : $"{type.Name}<{string.Join(", ", type.TypeParameters.Select(p => p.Name))}>";

    private static string Keyword(INamedTypeSymbol type)
        => (type.IsRecord, type.TypeKind) switch
        {
            (true, TypeKind.Struct) => "record struct",
            (true, _) => "record",
            (_, TypeKind.Struct) => "struct",
            (_, TypeKind.Interface) => "interface",
            _ => "class",
        };

    private static bool IsPartial(INamedTypeSymbol type)
        => type.DeclaringSyntaxReferences.All(r => r.GetSyntax() is TypeDeclarationSyntax declaration &&
                                                   declaration.Modifiers.Any(SyntaxKind.PartialKeyword));

    private static bool IsOrdinaryClass(ITypeSymbol type)
        => type is { TypeKind: TypeKind.Class, SpecialType: not (SpecialType.System_Object or SpecialType.System_ValueType or SpecialType.System_Enum) };

    /// <summary>
    ///     Whether a value of <paramref name="content" />, a value type or a type parameter, can also be a <paramref name="target" />.
    /// </summary>
    private static bool MayHold(UnionCase content, UnionCase target, Compilation compilation)
        => content.Type is ITypeParameterSymbol || target.Type is ITypeParameterSymbol ||
           compilation.ClassifyConversion(content.Type, target.Type).IsBoxing;

    private static UnionInfo GetUnion(GeneratorAttributeSyntaxContext context)
    {
        var union = (INamedTypeSymbol)context.TargetSymbol;
        var name = union.ToDisplayString(NameFormat);
        var location = union.Locations.FirstOrDefault();

        var constructors = union.InstanceConstructors
            .Where(c => c is { DeclaredAccessibility: Accessibility.Public, IsImplicitlyDeclared: false, Parameters.Length: 1 } &&
                        c.Parameters[0].RefKind is RefKind.None or RefKind.In)
            .ToList();

        var cases = new List<UnionCase>();

        if (!IsPartial(union) || GetContainingTypes(union).Any(type => !IsPartial(type)))
        {
            return Invalid("the struct and the types around it have to be partial.");
        }

        foreach (var constructor in constructors)
        {
            var parameter = constructor.Parameters[0];
            var typeName = parameter.Type.ToDisplayString(NameFormat);

            if (!constructor.IsPartialDefinition || constructor.PartialImplementationPart is { })
            {
                return Invalid($"the compiler takes every public constructor with one parameter for a case, so the one with '{typeName}' has to be partial and without a body.", constructor);
            }

            if (parameter.Type.IsRefLikeType || parameter.Type.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer or TypeKind.Dynamic)
            {
                return Invalid($"a '{typeName}' cannot be kept in a union.", constructor);
            }

            var unionCase = CreateCase(parameter, cases.Count(c => c.Number > 0) + 1);

            if (cases.Any(c => c.TypeName == unionCase.TypeName))
            {
                return Invalid($"'{unionCase.Type.ToDisplayString(NameFormat)}' is a case already; with and without '?' it is the same one.", constructor);
            }

            cases.Add(unionCase);
        }

        if (cases.Count == 0)
        {
            return Invalid("it has no case, a public partial constructor with one parameter.");
        }

        var hintName = union.ToDisplayString().Replace('<', '{').Replace('>', '}');

        return new($"{hintName}_TypedUnion.g.cs", GenerateSource(union, cases, context.SemanticModel.Compilation), name, null, null);

        UnionInfo Invalid(string problem, ISymbol? symbol = null)
            => new(string.Empty, string.Empty, name, problem, symbol?.Locations.FirstOrDefault() ?? location);
    }

    private static UnionCase CreateCase(IParameterSymbol parameter, int nextNumber)
    {
        var isNullable = parameter.Type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T;
        var type = (isNullable ? ((INamedTypeSymbol)parameter.Type).TypeArguments[0] : parameter.Type).WithNullableAnnotation(NullableAnnotation.NotAnnotated);
        var typeName = type.ToDisplayString(TypeFormat);
        var parameterName = $"@{parameter.Name}";
        var modifier = parameter.RefKind == RefKind.In ? "in " : string.Empty;

        return new(
            type,
            typeName,
            type.IsValueType ? typeName : $"{typeName}?",
            type.IsReferenceType ? 0 : nextNumber,
            isNullable || !type.IsValueType,
            type.IsValueType,
            parameterName,
            $"{modifier}{parameter.Type.ToDisplayString(SignatureFormat)} {parameterName}");
    }

    #endregion

    private readonly record struct UnionInfo(string HintName, string Source, string Name, string? Problem, Location? Location);

    /// <summary>
    ///     One case; <paramref name="Number" /> is 0 for a reference type, which shares a field with the others.
    /// </summary>
    private sealed record class UnionCase(
        ITypeSymbol Type,
        string TypeName,
        string FieldType,
        int Number,
        bool CanBeNull,
        bool IsPlainValueType,
        string ParameterName,
        string Signature);
}
