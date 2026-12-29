#region "Header"

// File: EnumExtrasGenerator.cs
// Created 2026/08/22
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections.Immutable;
using System.ComponentModel;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

#endregion

namespace Istarnova.SourceGenerator.Common.Enums;

/// <summary>
///     Incremental source generator that adds an Istarnova convenience layer to enums marked with
///     <c>[EnumExtras]</c> (and <c>[EnumExtensions]</c> from NetEscapades), or named by
///     <c>[assembly: EnumExtras&lt;T&gt;]</c> when they come from another assembly. The generated code is a
///     second <c>partial</c> part of the <c>{Enum}Extensions</c> class that NetEscapades already emits,
///     so it can call the NetEscapades siblings (<c>GetValues()</c>, <c>ToStringFast()</c>) directly.
/// </summary>
[Generator]
public class EnumExtrasGenerator : IIncrementalGenerator
{
    #region "Constants"

    private const string EnumExtensionsAttributeName = "EnumExtensionsAttribute";
    private const string EnumExtensionsAttributeNamespace = "NetEscapades.EnumGenerators";

    private const string EnumExtrasAttributeFullName =
        "Istarnova.SourceGenerator.Attributes.Common.Enums.EnumExtrasAttribute";

    private const string ForeignEnumExtrasAttributeFullName = EnumExtrasAttributeFullName + "`1";

    // Attributes matched by their simple name, wherever they are declared.
    private const string DescriptionAttributeName = nameof(DescriptionAttribute);
    private const string DisplayAttributeName = "DisplayAttribute";
    private const string FlagsAttributeName = nameof(FlagsAttribute);
    private const string LocalizedDescriptionAttributeName = "LocalizedDescriptionAttribute";

    // Named arguments of [Display], [EnumExtensions] and [EnumExtras].
    private const string DisplayNameArgument = "Name";
    private const string ExtensionClassNameArgument = "ExtensionClassName";
    private const string ExtensionClassNamespaceArgument = "ExtensionClassNamespace";
    private const string GenerateDisplayNamesArgument = "GenerateDisplayNames";
    private const string GenerateFlagHelpersArgument = "GenerateFlagHelpers";
    private const string GenerateNavigationArgument = "GenerateNavigation";

    #endregion

    #region "Methods"

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var declaredEnums = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                EnumExtrasAttributeFullName,
                static (node, _) => node is EnumDeclarationSyntax,
                static (ctx, _) => GetDeclaredEnum(ctx));

        // An enum named twice would be added twice under one file name, which stops the whole generator.
        var foreignEnums = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                ForeignEnumExtrasAttributeFullName,
                static (node, _) => node is CompilationUnitSyntax,
                static (ctx, _) => GetForeignEnums(ctx))
            .SelectMany(static (infos, _) => infos)
            .Collect()
            .SelectMany(static (infos, _) => infos.GroupBy(i => i.EnumFullName).Select(g => g.First()));

        context.RegisterSourceOutput(declaredEnums, static (spc, info) => AddExtensions(spc, info));
        context.RegisterSourceOutput(foreignEnums, static (spc, info) => AddExtensions(spc, info));
    }

    private static void AddExtensions(SourceProductionContext context, EnumInfo info)
    {
        // The whole point is to reuse the NetEscapades-generated partial. Without it we have
        // nothing to dock onto and the emitted ToStringFast()/GetValues() calls would not exist.
        if (!info.HasEnumExtensions)
        {
            ReportDiagnostic(context, info, "EE001", "Missing [EnumExtensions]",
                $"Enum '{info.EnumName}' is marked with [EnumExtras] but not with " +
                "[EnumExtensions]. Add NetEscapades' [EnumExtensions], or [assembly: EnumExtensions<T>] for an enum of " +
                "another assembly, so the convenience layer can dock onto the generated extensions class.");
            return;
        }

        context.AddSource($"{info.EnumFullName.Replace("global::", string.Empty)}_EnumExtensionsExtra.g.cs", GenerateExtensions(info));
    }

    private static void AppendDisplayList(StringBuilder sb, EnumInfo info)
    {
        sb.AppendLine($$"""
                /// <summary>Key/display-name pairs for all values (UI dropdowns).</summary>
                public static EnumKeyValue<{{info.EnumFullName}}>[] GetDisplayList()
                {
                    var values = GetValues();
                    var result = new EnumKeyValue<{{info.EnumFullName}}>[values.Length];
                    for (var i = 0; i < values.Length; i++)
                    {
                        result[i] = new EnumKeyValue<{{info.EnumFullName}}>(values[i], values[i].GetDisplayName());
                    }

                    return result;
                }

            """);
    }

    private static void AppendDisplayName(
        StringBuilder sb,
        EnumInfo info,
        IReadOnlyDictionary<string, string> resourceManagerFieldByType)
    {
        var hasExplicit = info.Members.Any(m => m.Kind is DisplayKind.Localized or DisplayKind.Literal);

        sb.AppendLine("    /// <summary>Resolves the display name (localized where available).</summary>");

        // No explicit display metadata anywhere -> delegate straight to the NetEscapades sibling.
        if (!hasExplicit)
        {
            sb.AppendLine($$"""
                    public static string GetDisplayName(this {{info.EnumFullName}} value)
                        => value.ToStringFast();

                """);
            return;
        }

        sb.AppendLine($$"""
                public static string GetDisplayName(this {{info.EnumFullName}} value) => value switch
                {
            """);

        foreach (var member in info.Members)
        {
            var memberRef = $"{info.EnumFullName}.{member.Name}";

            switch (member.Kind)
            {
                case DisplayKind.Localized:
                    var field = resourceManagerFieldByType[member.ResourceTypeFullName!];
                    sb.AppendLine(
                        $"        {memberRef} => {field}.GetString({SymbolDisplay.FormatLiteral(member.DisplayText!, true)}) ?? nameof({memberRef}),");
                    break;

                case DisplayKind.Literal:
                    sb.AppendLine($"        {memberRef} => {SymbolDisplay.FormatLiteral(member.DisplayText!, true)},");
                    break;

                // NameOnly members fall through to the default arm.
            }
        }

        sb.AppendLine("""
                    _ => value.ToStringFast(),
                };

            """);
    }

    private static void AppendFlagHelpers(StringBuilder sb, EnumInfo info)
    {
        sb.AppendLine($$"""
                /// <summary>Combines multiple flags into a single value.</summary>
                public static {{info.EnumFullName}} CombineFlags(params {{info.EnumFullName}}[] values)
                {
                    long combined = 0;
                    foreach (var value in values)
                    {
                        combined |= (long)value;
                    }

                    return ({{info.EnumFullName}})combined;
                }

                /// <summary>Splits a combined flags value into its individual set flags.</summary>
                public static {{info.EnumFullName}}[] GetFlags(this {{info.EnumFullName}} value)
                {
                    var result = new global::System.Collections.Generic.List<{{info.EnumFullName}}>();
                    var combined = (long)value;
                    foreach (var candidate in GetValues())
                    {
                        var flag = (long)candidate;
                        if (flag != 0 && (combined & flag) == flag)
                        {
                            result.Add(candidate);
                        }
                    }

                    return result.ToArray();
                }

            """);
    }

    private static void AppendNavigation(StringBuilder sb, EnumInfo info)
    {
        sb.AppendLine($$"""
                /// <summary>Next value in declaration order (circular).</summary>
                public static {{info.EnumFullName}} GetNext(this {{info.EnumFullName}} value)
                {
                    var values = GetValues();
                    var index = global::System.Array.IndexOf(values, value);
                    return index < 0 ? default : values[(index + 1) % values.Length];
                }

                /// <summary>Previous value in declaration order (circular).</summary>
                public static {{info.EnumFullName}} GetPrevious(this {{info.EnumFullName}} value)
                {
                    var values = GetValues();
                    var index = global::System.Array.IndexOf(values, value);
                    return index < 0 ? default : values[index == 0 ? values.Length - 1 : index - 1];
                }

            """);
    }

    private static void AppendNumericHelpers(StringBuilder sb, EnumInfo info)
    {
        sb.AppendLine($$"""
                /// <summary>Underlying value as <see cref="long"/>.</summary>
                public static long ToInt64(this {{info.EnumFullName}} value) => (long)value;

                /// <summary>Underlying value as an uppercase hexadecimal string (no prefix).</summary>
                public static string ToHexString(this {{info.EnumFullName}} value) => ((long)value).ToString("X");
            """);
    }

    private static void AppendTryGetByValue(StringBuilder sb, EnumInfo info)
    {
        sb.AppendLine($$"""
                /// <summary>The member with this underlying value; false where no member has it.</summary>
                public static bool TryGetByValue(long value, out {{info.EnumFullName}} result)
                {
                    switch (value)
                    {
            """);

        // Aliases share a value, and a switch refuses a duplicate label: the first declared member wins.
        foreach (var member in info.Members.GroupBy(m => m.Value).Select(g => g.First()))
        {
            sb.AppendLine($$"""
                            case {{member.Value}}L:
                                result = {{info.EnumFullName}}.{{member.Name}};
                                return true;
                """);
        }

        sb.AppendLine($$"""
                    }

                    result = default;
                    return false;
                }

                /// <summary>As the <see cref="long"/> overload; a missing value has no member.</summary>
                public static bool TryGetByValue(long? value, out {{info.EnumFullName}} result)
                {
                    result = default;
                    return value is { } number && TryGetByValue(number, out result);
                }

                /// <summary>As the <see cref="long"/> overload.</summary>
                public static bool TryGetByValue(int value, out {{info.EnumFullName}} result)
                    => TryGetByValue((long)value, out result);

                /// <summary>As the <see cref="long"/> overload; a missing value has no member.</summary>
                public static bool TryGetByValue(int? value, out {{info.EnumFullName}} result)
                    => TryGetByValue((long?)value, out result);

            """);
    }

    private static void AppendTryParseByDisplayName(StringBuilder sb, EnumInfo info)
    {
        sb.AppendLine($$"""
                /// <summary>Reverse lookup from a display name to the enum value.</summary>
                public static bool TryParseByDisplayName(string? displayName, out {{info.EnumFullName}} result, global::System.StringComparison comparison = global::System.StringComparison.OrdinalIgnoreCase)
                {
                    result = default;
                    if (string.IsNullOrWhiteSpace(displayName))
                    {
                        return false;
                    }

                    foreach (var pair in GetDisplayList())
                    {
                        if (string.Equals(pair.Value, displayName, comparison))
                        {
                            result = pair.Key;
                            return true;
                        }
                    }

                    return false;
                }

            """);
    }

    private static void AppendValuesDescending(StringBuilder sb, EnumInfo info)
    {
        sb.AppendLine($$"""
                /// <summary>The members from the highest underlying value down; an alias appears once.</summary>
                public static {{info.EnumFullName}}[] GetValuesDescending()
                    => new {{info.EnumFullName}}[]
                    {
            """);

        // Aliases share a value: the first declared member stands for all of them, as in TryGetByValue.
        foreach (var member in info.Members.GroupBy(m => m.Value).Select(g => g.First()).OrderByDescending(m => m.Value))
        {
            sb.AppendLine($"            {info.EnumFullName}.{member.Name},");
        }

        sb.AppendLine("""
                    };

            """);
    }

    private static string GenerateExtensions(EnumInfo info)
    {
        var sb = new StringBuilder();

        sb.AppendLine($$"""
            // <auto-generated />
            #nullable enable
            #pragma warning disable // Obsolete members of an enum, which nobody can change here

            using Istarnova.Common.Enums;

            {{GeneratedNamespace.Declaration(info.Namespace)}}

            // Second partial part of the class NetEscapades already emits, which says whether it is public or internal.
            static partial class {{info.ClassName}}
            {
            """);

        // Cached ResourceManager fields, one per distinct resource type used by localized members.
        var resourceTypes = info.Members
            .Where(m => m is { Kind: DisplayKind.Localized, ResourceTypeFullName: { } })
            .Select(m => m.ResourceTypeFullName!)
            .Distinct()
            .ToImmutableArray();

        var resourceManagerFieldByType = resourceTypes
            .Select((type, index) => (type, field: $"__resourceManager{index}"))
            .ToDictionary(x => x.type, x => x.field);

        // The resource class's own manager, not one built from the type: the compiler names an embedded resource
        // after the folder it sits in, so a manager made from the type's name misses a resource that was moved.
        foreach (var type in resourceTypes)
        {
            sb.AppendLine(
                $"    private static readonly global::System.Resources.ResourceManager {resourceManagerFieldByType[type]} " +
                $"= {type}.ResourceManager;");
        }

        if (resourceTypes.Length > 0)
        {
            sb.AppendLine();
        }

        if (info.GenerateDisplayNames)
        {
            AppendDisplayName(sb, info, resourceManagerFieldByType);
            AppendDisplayList(sb, info);
            AppendTryParseByDisplayName(sb, info);
        }

        if (info.GenerateNavigation)
        {
            AppendNavigation(sb, info);
        }

        if (info is { GenerateFlagHelpers: true, IsFlags: true })
        {
            AppendFlagHelpers(sb, info);
        }

        AppendValuesDescending(sb, info);
        AppendTryGetByValue(sb, info);
        AppendNumericHelpers(sb, info);

        sb.AppendLine("}");

        return sb.ToString();
    }

    private static EnumInfo GetDeclaredEnum(GeneratorAttributeSyntaxContext context)
        => GetEnumInfo((INamedTypeSymbol)context.TargetSymbol, context.Attributes[0],
            context.TargetSymbol.GetAttributes().FirstOrDefault(IsEnumExtensions), context.TargetSymbol.Locations.FirstOrDefault());

    private static ImmutableArray<EnumInfo> GetForeignEnums(GeneratorAttributeSyntaxContext context)
    {
        var enumExtensions = context.TargetSymbol.GetAttributes().Where(IsEnumExtensions).ToImmutableArray();
        var enums = ImmutableArray.CreateBuilder<EnumInfo>();

        foreach (var attribute in context.Attributes)
        {
            if (GetForeignEnum(attribute) is { } enumSymbol)
            {
                enums.Add(GetEnumInfo(enumSymbol, attribute,
                    enumExtensions.FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(GetForeignEnum(a), enumSymbol)),
                    attribute.ApplicationSyntaxReference?.GetSyntax().GetLocation()));
            }
        }

        return enums.ToImmutable();
    }

    private static INamedTypeSymbol? GetForeignEnum(AttributeData attribute)
        => attribute.AttributeClass is { TypeArguments: [INamedTypeSymbol { TypeKind: TypeKind.Enum } enumSymbol] } ? enumSymbol : null;

    private static bool IsEnumExtensions(AttributeData attribute)
        => attribute.AttributeClass is { Name: EnumExtensionsAttributeName } cls &&
           cls.ContainingNamespace.ToDisplayString() == EnumExtensionsAttributeNamespace;

    private static object? GetNamedArgument(AttributeData? attribute, string name)
        => attribute?.NamedArguments.FirstOrDefault(a => a.Key == name).Value.Value;

    private static EnumInfo GetEnumInfo(INamedTypeSymbol enumSymbol, AttributeData attribute, AttributeData? enumExtensions, Location? location)
    {
        var isFlags = enumSymbol.GetAttributes().Any(a => a.AttributeClass?.Name == FlagsAttributeName);

        var generateDisplayNames = GetNamedArgument(attribute, GenerateDisplayNamesArgument) is not false;
        var generateNavigation = GetNamedArgument(attribute, GenerateNavigationArgument) is not false;
        var generateFlagHelpers = GetNamedArgument(attribute, GenerateFlagHelpersArgument) is not false;

        var members = enumSymbol.GetMembers()
            .OfType<IFieldSymbol>()
            .Where(f => f is { IsStatic: true, HasConstantValue: true })
            .Select(GetMemberInfo)
            .ToImmutableArray();

        return new EnumInfo(
            GetNamedArgument(enumExtensions, ExtensionClassNamespaceArgument) as string ?? GeneratedNamespace.Of(enumSymbol),
            GetNamedArgument(enumExtensions, ExtensionClassNameArgument) as string ?? $"{enumSymbol.Name}Extensions",
            enumSymbol.Name,
            enumSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
            enumExtensions is { },
            isFlags,
            generateDisplayNames,
            generateNavigation,
            generateFlagHelpers,
            members,

            // Only the diagnostic needs it, and it changes with every line added above the enum.
            enumExtensions is null ? location : null);
    }

    private static MemberInfo GetMemberInfo(IFieldSymbol field)
    {
        // A ulong member above long.MaxValue keeps its bit pattern, the same value a (long) cast of it yields.
        var value = field.ConstantValue is ulong unsignedValue
            ? unchecked((long)unsignedValue)
            : Convert.ToInt64(field.ConstantValue);

        foreach (var attribute in field.GetAttributes())
        {
            var attributeName = attribute.AttributeClass?.Name;

            switch (attributeName)
            {
                // [LocalizedDescription(key, resourceType)] -> runtime, culture-aware resolution.
                // Matched by simple name to stay decoupled from the consumer's namespace.
                case LocalizedDescriptionAttributeName when attribute.ConstructorArguments.Length >= 2:
                {
                    var key = attribute.ConstructorArguments[0].Value as string;

                    if (!string.IsNullOrEmpty(key) &&
                        attribute.ConstructorArguments[1].Value is INamedTypeSymbol resourceType)
                    {
                        return new(
                            field.Name,
                            value,
                            DisplayKind.Localized,
                            key!,
                            resourceType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat));
                    }

                    break;
                }
                // [Display(Name = "...")] -> compile-time literal.
                case DisplayAttributeName:
                {
                    var name = GetNamedArgument(attribute, DisplayNameArgument) as string;

                    if (!string.IsNullOrEmpty(name))
                    {
                        return new(field.Name, value, DisplayKind.Literal, name!, null);
                    }

                    break;
                }
                // [Description("...")] -> compile-time literal.
                case DescriptionAttributeName when attribute.ConstructorArguments.Length >= 1:
                {
                    var description = attribute.ConstructorArguments[0].Value as string;

                    if (!string.IsNullOrEmpty(description))
                    {
                        return new(field.Name, value, DisplayKind.Literal, description!, null);
                    }

                    break;
                }
            }
        }

        return new(field.Name, value, DisplayKind.NameOnly, null, null);
    }

    private static void ReportDiagnostic(
        SourceProductionContext context,
        EnumInfo enumInfo,
        string id,
        string title,
        string message)
    {
        var diagnostic = Diagnostic.Create(
            new(
                id,
                title,
                message,
                "EnumExtras",
                DiagnosticSeverity.Warning,
                true),
            enumInfo.Location);

        context.ReportDiagnostic(diagnostic);
    }

    #endregion

    private readonly record struct EnumInfo(
        string Namespace,
        string ClassName,
        string EnumName,
        string EnumFullName,
        bool HasEnumExtensions,
        bool IsFlags,
        bool GenerateDisplayNames,
        bool GenerateNavigation,
        bool GenerateFlagHelpers,
        EquatableArray<MemberInfo> Members,
        Location? Location);

    private readonly record struct MemberInfo(
        string Name,
        long Value,
        DisplayKind Kind,
        string? DisplayText,
        string? ResourceTypeFullName);

    private enum DisplayKind
    {
        NameOnly,
        Literal,
        Localized,
    }
}
