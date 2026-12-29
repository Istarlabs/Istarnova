#region "Header"

// File: ControllerSourceGenerator.cs
// Created 2026/02/12
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

using System.Collections.Immutable;
using System.Text;
using Istarnova.SourceGenerator.Common;
using Istarnova.SourceGenerator.Data.Equatable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Istarnova.SourceGenerator.Controller;

/// <summary>
/// Incremental source generator that generates API controllers from repository interfaces marked with GenerateApiControllerAttribute.
/// </summary>
[Generator]
public class ControllerSourceGenerator : IIncrementalGenerator
{
    private const string GenerateApiControllerAttributeFullName = "Istarnova.SourceGenerator.Attributes.Controller.GenerateApiControllerAttribute";

    // Named arguments of [GenerateApiController].
    private const string AuthRequiredArgument = "AuthRequired";
    private const string ParentRouteArgument = "ParentRoute";
    private const string RouteArgument = "Route";

    // The interfaces whose first type argument is the entity.
    private const string BaseRepositoryInterfaceName = "IBaseRepository";
    private const string RepositoryInterfacePrefix = "IRepository";

    private const string AsyncSuffix = "Async";
    private const string CancellationTokenFullName = "System.Threading.CancellationToken";
    private const string CancellationTokenParameterName = "cancellationToken";

    // The attributes that say which requests an endpoint answers.
    private const string HttpDelete = "HttpDelete";
    private const string HttpGet = "HttpGet";
    private const string HttpPost = "HttpPost";
    private const string HttpPut = "HttpPut";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var interfaceDeclarations = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                GenerateApiControllerAttributeFullName,
                predicate: static (node, _) => node is InterfaceDeclarationSyntax,
                transform: static (ctx, _) => GetInterfaceInfo(ctx))
            .Where(static info => info is { });

        context.RegisterSourceOutput(interfaceDeclarations, static (spc, interfaceInfo) =>
        {
            if (interfaceInfo is null)
            {
                return;
            }

            var info = interfaceInfo.Value;

            // Generate Controller
            var controllerCode = GenerateController(info);
            spc.AddSource($"{info.EntityName}Controller.g.cs", controllerCode);

            // Generate DTOs
            var dtoCode = GenerateDtos(info);
            spc.AddSource($"{info.EntityName}Dtos.g.cs", dtoCode);

            // Generate Mappers
            var mapperCode = GenerateMappers(info);
            spc.AddSource($"{info.EntityName}Mappers.g.cs", mapperCode);
        });
    }

    private static InterfaceInfo? GetInterfaceInfo(GeneratorAttributeSyntaxContext context)
    {
        if (context.TargetSymbol is not INamedTypeSymbol interfaceSymbol)
        {
            return null;
        }

        var entityType = GetEntityType(interfaceSymbol);
        if (entityType is null)
        {
            return null;
        }

        var attribute = context.Attributes.FirstOrDefault();
        if (attribute is null)
        {
            return null;
        }

        var config = ParseAttributeConfig(attribute);
        var methods = GetAllInterfaceMethods(interfaceSymbol, entityType);
        var keyMethod = methods.Where(m => m.ReturnType.IsEntity && IsByKey(m, entityType.Name)).Select(m => (MethodInfo?)m).FirstOrDefault();
        var declaredKeys = GetDeclaredKeys(entityType);
        var routeKeys = keyMethod is { } method ? GetRouteKeys(method, entityType, declaredKeys) : [];
        ImmutableArray<string> keyProperties = [.. declaredKeys, .. routeKeys];
        var entityProperties = GetEntityProperties(entityType, keyProperties);

        return new InterfaceInfo(
            interfaceSymbol.ToDisplayString(),
            entityType.Name,
            GeneratedNamespace.Of(entityType),
            config,
            methods,
            keyMethod,
            routeKeys,
            !keyProperties.IsEmpty,
            entityProperties);
    }

    private static INamedTypeSymbol? GetEntityType(INamedTypeSymbol interfaceSymbol)
    {
        foreach (var baseInterface in interfaceSymbol.AllInterfaces.Concat([interfaceSymbol]))
        {
            if ((baseInterface.Name.StartsWith(RepositoryInterfacePrefix) && baseInterface.TypeArguments.Length > 0) ||
                baseInterface is { Name: BaseRepositoryInterfaceName, TypeArguments.Length: > 0 })
            {
                return baseInterface.TypeArguments[0] as INamedTypeSymbol;
            }
        }

        return null;
    }

    private static ControllerConfig ParseAttributeConfig(AttributeData attribute)
    {
        string? route = null;

        // As the attribute has it: whoever leaves the argument out gets a controller that asks for a signed-in user.
        var authRequired = true;
        string? parentRoute = null;

        foreach (var namedArg in attribute.NamedArguments)
        {
            switch (namedArg.Key)
            {
                case RouteArgument:
                    route = namedArg.Value.Value?.ToString();
                    break;
                case AuthRequiredArgument:
                    authRequired = (bool)(namedArg.Value.Value ?? true);
                    break;
                case ParentRouteArgument:
                    parentRoute = namedArg.Value.Value?.ToString();
                    break;
            }
        }

        return new(route, authRequired, parentRoute);
    }

    private static ImmutableArray<MethodInfo> GetAllInterfaceMethods(INamedTypeSymbol interfaceSymbol, INamedTypeSymbol entityType)
        =>
        [
            .. interfaceSymbol.AllInterfaces.Insert(0, interfaceSymbol)
                .SelectMany(i => i.GetMembers().OfType<IMethodSymbol>())
                .Where(m => m is { MethodKind: MethodKind.Ordinary, IsStatic: false })
                .Select(m => ToMethodInfo(m, entityType)),
        ];

    private static MethodInfo ToMethodInfo(IMethodSymbol method, INamedTypeSymbol entityType)
    {
        var parameters = method.Parameters
            .Select(p => new ParameterInfo(
                p.Name,
                p.Type.ToDisplayString(),
                IsComplexType(p.Type),
                SymbolEqualityComparer.Default.Equals(p.Type, entityType),
                p.Type.ToDisplayString() == CancellationTokenFullName))
            .ToImmutableArray();

        return new(
            method.Name,
            method.Name.Replace(AsyncSuffix, ""),
            method.IsGenericMethod || method.Parameters.Any(p => p.RefKind != RefKind.None),
            parameters,
            AnalyzeReturnType(method.ReturnType, entityType));
    }

    /// <summary>
    ///     The key the entity names itself, with <c>[AutoEquatable(KeyProperties = "ShelfId, Position")]</c>.
    /// </summary>
    private static ImmutableArray<string> GetDeclaredKeys(INamedTypeSymbol entityType)
        =>
        [
            .. entityType.GetAttributes()
                .Where(a => a.AttributeClass?.ToDisplayString() == AutoEquatableGenerator.AutoEquatableAttributeFullName)
                .SelectMany(a => AutoEquatableGenerator.GetKeyPropertiesFromAttribute(a)?.Split(',') ?? [])
                .Select(name => name.Trim()),
        ];

    /// <summary>
    ///     The properties of the entity the parameters of the key method stand for, in their order; empty when one of them
    ///     cannot be told. A key of several parts is matched by name only: the declared order need not be that of the method.
    /// </summary>
    private static ImmutableArray<string> GetRouteKeys(MethodInfo keyMethod, INamedTypeSymbol entityType, ImmutableArray<string> declaredKeys)
    {
        var properties = new List<string>();
        for (var type = entityType; type is { }; type = type.BaseType)
        {
            properties.AddRange(type.GetMembers().OfType<IPropertySymbol>().Select(p => p.Name));
        }

        var keyParameters = keyMethod.Inputs.Select(p => p.Name).ToList();
        var isSingleKey = keyParameters.Count == 1 && declaredKeys.Length < 2;
        var routeKeys = keyParameters
            .Select(name => isSingleKey ? [.. declaredKeys, name, "Id", $"{entityType.Name}Id"] : new[] { name })
            .Select(names => names.Select(name => properties.Find(p => p.Equals(name, StringComparison.OrdinalIgnoreCase))).FirstOrDefault(p => p is { }))
            .OfType<string>()
            .ToImmutableArray();

        return routeKeys.Length == keyParameters.Count ? routeKeys : [];
    }

    private static ImmutableArray<EntityPropertyInfo> GetEntityProperties(INamedTypeSymbol entityType, ImmutableArray<string> keyProperties)
    {
        return
        [
            .. entityType.GetMembers()
                .OfType<IPropertySymbol>()
                .Where(p => p is { DeclaredAccessibility: Accessibility.Public, IsStatic: false, IsIndexer: false })
                .Select(p => new EntityPropertyInfo(
                    p.Name,
                    p.Type.ToDisplayString(),
                    IsNavigationProperty(p),
                    HasPublicSetter(p),
                    ShouldExcludeFromCreateDto(p),
                    ShouldExcludeFromUpdateDto(p) || keyProperties.Contains(p.Name))),
        ];
    }

    private static string GenerateController(InterfaceInfo info)
    {
        var entityName = info.EntityName;
        var controllerName = $"{entityName}Controller";
        var route = info.Config.Route ?? $"api/{ToKebabCase(entityName)}s";
        var authAttribute = info.Config.AuthRequired ? "[Authorize]" : "";

        var sb = new StringBuilder();

        sb.AppendLine("""
            // <auto-generated />
            #nullable enable
            using Microsoft.AspNetCore.Mvc;
            """);

        if (info.Config.AuthRequired)
        {
            sb.AppendLine("using Microsoft.AspNetCore.Authorization;");
        }

        sb.AppendLine($$"""
            {{GeneratedNamespace.Using(info.EntityNamespace)}}
            using Generated.Dtos;
            using Generated.Mappers;
            using System.Collections.Generic;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;

            namespace Generated.Controllers;

            {{authAttribute}}
            [ApiController]
            [Route({{SymbolDisplay.FormatLiteral(route, true)}})]
            public class {{controllerName}} : ControllerBase
            {
                private readonly {{info.InterfaceName}} _repository;

                public {{controllerName}}({{info.InterfaceName}} repository)
                {
                    _repository = repository;
                }

            """);

        var signatures = new HashSet<string>();
        var routes = new HashSet<string>();

        // The plainest name claims the plain route: GetAll before GetAllSorted.
        foreach (var method in info.Methods.OrderBy(m => m.ActionName.Length))
        {
            var obstacle = FindObstacle(method, info);

            if (obstacle is null)
            {
                var httpMethod = DetermineHttpMethod(method);
                var parameters = GenerateParameters(method, httpMethod, info);
                var routePath = GenerateRoutePath(method, info);

                // ASP.NET answers a request that two endpoints match with an error, so the second one goes by its full name.
                if (routes.Contains($"{httpMethod} {routePath}"))
                {
                    routePath = ToKebabCase(method.ActionName);
                }

                if (!signatures.Add($"{method.ActionName}({string.Join(", ", parameters.Select(p => p.Type))})"))
                {
                    obstacle = "one with the same name and parameters is there already";
                }
                else if (!routes.Add($"{httpMethod} {routePath}"))
                {
                    obstacle = $"the route \"{routePath}\" is taken";
                }
                else
                {
                    sb.AppendLine(GenerateEndpoint(method, httpMethod, routePath, parameters, info));
                }
            }

            if (obstacle is { })
            {
                sb.AppendLine($"    // No endpoint for {method.Name}: {obstacle}.");
                sb.AppendLine();
            }
        }

        sb.AppendLine("}");

        return sb.ToString();
    }

    /// <summary>
    ///     Why a method cannot become an endpoint, or <c>null</c> if it can.
    /// </summary>
    private static string? FindObstacle(MethodInfo method, InterfaceInfo info)
    {
        if (method.IsGenericOrByReference)
        {
            return "a request cannot supply type arguments or ref parameters";
        }

        if (method.Parameters.Count(p => p.IsComplexType || p.IsEntity) > 1)
        {
            return "a request has only one body";
        }

        if (!LoadsEntity(method))
        {
            return null;
        }

        if (info.KeyMethod is null)
        {
            return $"there is no Get or GetById that finds the {info.EntityName} by its key";
        }

        if (DetermineHttpMethod(method) == HttpDelete)
        {
            return info.Methods.Any(m => DetermineHttpMethod(m) == HttpDelete && IsByKey(m, info.EntityName))
                ? "another method deletes by key"
                : null;
        }

        // Otherwise the key would be part of the body, and a request without it would overwrite it with 0.
        return info.IsKeyKnown
            ? null
            : $"the key of {info.EntityName} is not known, name it with [AutoEquatable(KeyProperties = ...)]";
    }

    private static string GenerateEndpoint(MethodInfo method, string httpMethod, string routePath, List<(string Type, string Name)> parameters, InterfaceInfo info)
    {
        var (resultType, resultStatements) = GenerateResult(method, httpMethod, info);
        var isAsync = method.ReturnType.IsAwaitable || (LoadsEntity(method) && info.KeyMethod is { ReturnType.IsAwaitable: true });
        var returnType = isAsync ? $"async Task<ActionResult{resultType}>" : $"ActionResult{resultType}";

        return $$"""
                [{{httpMethod}}("{{routePath}}")]
                public {{returnType}} {{method.ActionName}}({{string.Join(", ", parameters.Select(p => $"{p.Type} {p.Name}"))}})
                {
            {{GenerateEntityStatements(method, httpMethod, info)}}{{resultStatements}}
                }

            """;
    }

    private static string DetermineHttpMethod(MethodInfo method)
    {
        var methodName = method.Name;

        if (methodName.StartsWith("Get") || methodName.StartsWith("Search") || methodName.StartsWith("Query"))
        {
            return HttpGet;
        }

        if (IsCreate(method))
        {
            return HttpPost;
        }

        if (methodName.StartsWith("Update") || methodName.StartsWith("Modify"))
        {
            return HttpPut;
        }

        if (methodName.StartsWith("Delete") || methodName.StartsWith("Remove"))
        {
            return HttpDelete;
        }

        // The name says nothing: what needs a body or returns nothing is not a query.
        return method.ReturnType.TypeName is null || method.Parameters.Any(p => p.IsComplexType || p.IsEntity) ? HttpPost : HttpGet;
    }

    private static bool IsCreate(MethodInfo method)
        => method.Name.StartsWith("Create") || method.Name.StartsWith("Add");

    /// <summary>
    ///     Whether the method finds or deletes the one entity with the key: <c>Get(id)</c>, <c>GetBookById(id)</c>, <c>DeleteById(id)</c>.
    /// </summary>
    private static bool IsByKey(MethodInfo method, string entityName)
        => method.Inputs.Any() && !method.Inputs.Any(p => p.IsComplexType || p.IsEntity) &&
           method.ActionName.Replace(entityName, "") switch
           {
               "Get" or "GetById" => method.ReturnType.IsEntity,
               "Delete" or "DeleteById" or "Remove" or "RemoveById" => true,
               _ => false,
           };

    /// <summary>
    ///     Whether the endpoint has to load the entity the method changes or deletes. The request names it by its key.
    /// </summary>
    private static bool LoadsEntity(MethodInfo method)
        => method.Parameters.Any(p => p.IsEntity) && DetermineHttpMethod(method) is HttpPut or HttpDelete;

    private static string GenerateRoutePath(MethodInfo method, InterfaceInfo info)
    {
        var actionName = method.ActionName;

        if (IsByKey(method, info.EntityName))
        {
            return GenerateKeyRoute(method);
        }

        if (actionName.StartsWith("GetAll") && !actionName.Contains("By"))
        {
            return "";
        }

        if (actionName.StartsWith("GetBy") || actionName.StartsWith("SearchBy"))
        {
            var suffix = ExtractSuffixFromMethodName(actionName);
            if (!string.IsNullOrEmpty(suffix))
            {
                return $"by-{ToKebabCase(suffix)}";
            }
        }

        var cleanName = actionName
            .Replace("GetAll", "")
            .Replace("Get", "")
            .Replace("Create", "")
            .Replace("Update", "")
            .Replace("Delete", "")
            .Replace("Search", "search")
            .Replace("By", "/by");

        // A leading slash would take the endpoint out of the route of the controller.
        var path = ToKebabCase(cleanName).TrimStart('/');

        return LoadsEntity(method) && info.KeyMethod is { } keyMethod
            ? $"{GenerateKeyRoute(keyMethod)}/{path}".TrimEnd('/')
            : path;
    }

    private static string GenerateKeyRoute(MethodInfo method)
        => string.Join("/", method.Inputs.Select(p => $"{{{p.Name}}}"));

    private static string ExtractSuffixFromMethodName(string actionName)
    {
        var parts = actionName.Split(["By"], StringSplitOptions.None);

        return parts.Length > 1 ? parts[1].Replace("Id", "") : "";
    }

    private static ReturnTypeInfo AnalyzeReturnType(ITypeSymbol returnType, INamedTypeSymbol entityType)
    {
        var isAwaitable = returnType.Name is "Task" or "ValueTask";
        var resultType = isAwaitable ? ((INamedTypeSymbol)returnType).TypeArguments.FirstOrDefault() : returnType;

        if (resultType is null or { SpecialType: SpecialType.System_Void })
        {
            return new(false, false, false, false, isAwaitable, null);
        }

        var isCollection = resultType.AllInterfaces.Concat([resultType])
            .OfType<INamedTypeSymbol>()
            .Any(i => i.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T &&
                      SymbolEqualityComparer.Default.Equals(i.TypeArguments[0], entityType));

        return new(
            isCollection,
            SymbolEqualityComparer.Default.Equals(resultType, entityType),
            resultType.NullableAnnotation != NullableAnnotation.NotAnnotated,
            resultType.SpecialType == SpecialType.System_Boolean,
            isAwaitable,
            resultType.ToDisplayString());
    }

    /// <summary>
    ///     The parameters of the endpoint: those of the method, with a DTO in place of the entity and the key in front when the
    ///     entity has to be loaded.
    /// </summary>
    private static List<(string Type, string Name)> GenerateParameters(MethodInfo method, string httpMethod, InterfaceInfo info)
    {
        var parameters = new List<(string Type, string Name)>();
        var inputs = LoadsEntity(method) && info.KeyMethod is { } keyMethod ? keyMethod.Inputs.Concat(method.Inputs) : method.Inputs;

        // Update(int id, Book item) names the key itself.
        foreach (var parameter in inputs.GroupBy(p => p.Name).Select(g => g.First()))
        {
            if (!parameter.IsEntity)
            {
                parameters.Add((parameter.IsComplexType ? $"[FromBody] {parameter.FullTypeName}" : parameter.FullTypeName, parameter.Name));
            }
            else if (httpMethod != HttpDelete)
            {
                parameters.Add(($"[FromBody] {(httpMethod == HttpPut ? "Update" : "Create")}{info.EntityName}Dto", "dto"));
            }
        }

        parameters.Add((nameof(CancellationToken), CancellationTokenParameterName));

        return parameters;
    }

    private static bool IsComplexType(ITypeSymbol type)
    {
        if (type is { TypeKind: TypeKind.Class, SpecialType: SpecialType.None })
        {
            return type.Name != "String";
        }

        return false;
    }

    /// <summary>
    ///     The statements that put the entity the method takes into the variable <c>entity</c>; empty when it takes none.
    /// </summary>
    private static string GenerateEntityStatements(MethodInfo method, string httpMethod, InterfaceInfo info)
    {
        if (!method.Parameters.Any(p => p.IsEntity))
        {
            return "";
        }

        if (!LoadsEntity(method) || info.KeyMethod is not { } keyMethod)
        {
            return """
                        var entity = dto.ToEntity();

                """;
        }

        var update = httpMethod == HttpPut
            ? """
                        entity.UpdateFrom(dto);

                """
            : "";

        return $$"""
                    var entity = {{BuildRepositoryMethodCall(keyMethod)}};
                    if (entity is null) return NotFound();

            """ + update;
    }

    /// <summary>
    ///     The type argument of the <c>ActionResult</c> and the statements that call the method and answer the request.
    /// </summary>
    private static (string ResultType, string Statements) GenerateResult(MethodInfo method, string httpMethod, InterfaceInfo info)
    {
        var returnType = method.ReturnType;
        var methodCall = BuildRepositoryMethodCall(method);
        var dtoName = $"{info.EntityName}Dto";

        if (returnType.TypeName is null)
        {
            return ("", $"""
                        {methodCall};
                        return NoContent();
                """);
        }

        var (resultType, answer) = returnType switch
        {
            { IsCollection: true } => ($"<IEnumerable<{dtoName}>>", "return Ok(result.Select(e => e.ToDto()));"),
            { IsEntity: true, IsNullable: true } => ($"<{dtoName}>", "return result is null ? NotFound() : Ok(result.ToDto());"),
            { IsEntity: true } => ($"<{dtoName}>", "return Ok(result.ToDto());"),
            { IsBool: true } when httpMethod is HttpPut or HttpDelete => ("", "return result ? NoContent() : NotFound();"),
            { IsBool: true } when IsCreate(method) && method.Parameters.Any(p => p.IsEntity) => ($"<{dtoName}>", $"return result ? {GenerateCreatedResult(info)} : BadRequest();"),
            { IsBool: true } when IsCreate(method) => ("", "return result ? Ok() : BadRequest();"),
            _ => ($"<{returnType.TypeName}>", "return Ok(result);"),
        };

        return (resultType, $"""
                    var result = {methodCall};
                    {answer}
            """);
    }

    /// <summary>
    ///     The answer to a created entity, with its address when the interface can find it by its key.
    /// </summary>
    private static string GenerateCreatedResult(InterfaceInfo info)
    {
        if (info.KeyMethod is not { } keyMethod || info.RouteKeys.IsEmpty)
        {
            return "StatusCode(201, entity.ToDto())";
        }

        var routeValues = keyMethod.Inputs.Zip(info.RouteKeys, (parameter, property) => $"{parameter.Name} = entity.{property}");

        return $"CreatedAtAction(nameof({keyMethod.ActionName}), new {{ {string.Join(", ", routeValues)} }}, entity.ToDto())";
    }

    private static string BuildRepositoryMethodCall(MethodInfo method)
    {
        var arguments = method.Parameters.Select(p => p switch
        {
            { IsCancellationToken: true } => CancellationTokenParameterName,
            { IsEntity: true } => "entity",
            _ => p.Name,
        });

        return $"{(method.ReturnType.IsAwaitable ? "await " : "")}_repository.{method.Name}({string.Join(", ", arguments)})";
    }

    private static string GenerateDtos(InterfaceInfo info)
    {
        var entityName = info.EntityName;
        var properties = info.EntityProperties;

        var sb = new StringBuilder();

        // Main DTO
        sb.AppendLine($$"""
            // <auto-generated />
            #nullable enable
            using System;

            namespace Generated.Dtos;

            public record {{entityName}}Dto
            {
            """);

        foreach (var prop in properties)
        {
            if (prop.IsNavigationProperty || !prop.HasPublicSetter)
            {
                continue;
            }

            sb.AppendLine($"    public {prop.TypeName} {prop.Name} {{ get; init; }} = default!;");
        }

        // Create DTO
        sb.AppendLine($$"""
            }

            public record Create{{entityName}}Dto
            {
            """);

        foreach (var prop in properties)
        {
            if (prop.ExcludeFromCreateDto)
            {
                continue;
            }

            sb.AppendLine($"    public {prop.TypeName} {prop.Name} {{ get; init; }} = default!;");
        }

        // Update DTO
        sb.AppendLine($$"""
            }

            public record Update{{entityName}}Dto
            {
            """);

        foreach (var prop in properties)
        {
            if (prop.ExcludeFromUpdateDto)
            {
                continue;
            }

            sb.AppendLine($"    public {prop.TypeName} {prop.Name} {{ get; init; }} = default!;");
        }

        sb.AppendLine("}");

        return sb.ToString();
    }

    private static bool ShouldExcludeFromCreateDto(IPropertySymbol prop)
        => IsNavigationProperty(prop) || !HasPublicSetter(prop) ||
           prop.Name is "Id" or "CreatedAt" or "UpdatedAt" or "CreatedBy" or "UpdatedBy";

    private static bool ShouldExcludeFromUpdateDto(IPropertySymbol prop)
        => IsNavigationProperty(prop) || !HasPublicSetter(prop) || prop.SetMethod is { IsInitOnly: true } ||
           prop.Name is "Id" or "CreatedAt" or "CreatedBy";

    private static bool HasPublicSetter(IPropertySymbol prop)
        => prop.SetMethod is { DeclaredAccessibility: Accessibility.Public };

    private static bool IsNavigationProperty(IPropertySymbol property)
    {
        var type = property.Type;

        if (type is not INamedTypeSymbol namedType)
        {
            return false;
        }

        if (namedType.OriginalDefinition.ToString().StartsWith("System.Collections"))
        {
            return true;
        }

        if (property.IsVirtual)
        {
            return true;
        }

        var typeName = namedType.Name;

        return typeName.EndsWith("Entity") || typeName.EndsWith("Model");
    }

    private static string GenerateMappers(InterfaceInfo info)
    {
        var entityName = info.EntityName;
        var properties = info.EntityProperties;

        var sb = new StringBuilder();

        // ToDto
        sb.AppendLine($$"""
            // <auto-generated />
            #nullable enable
            {{GeneratedNamespace.Using(info.EntityNamespace)}}
            using Generated.Dtos;

            namespace Generated.Mappers;

            public static class {{entityName}}Mappers
            {
                public static {{entityName}}Dto ToDto(this {{entityName}} entity)
                {
                    return new {{entityName}}Dto
                    {
            """);

        foreach (var prop in properties.Where(p => !p.IsNavigationProperty && p.HasPublicSetter))
        {
            sb.AppendLine($"            {prop.Name} = entity.{prop.Name},");
        }

        // ToEntity (from Create)
        sb.AppendLine($$"""
                    };
                }

                public static {{entityName}} ToEntity(this Create{{entityName}}Dto dto)
                {
                    return new {{entityName}}
                    {
            """);

        foreach (var prop in properties.Where(p => !p.ExcludeFromCreateDto))
        {
            sb.AppendLine($"            {prop.Name} = dto.{prop.Name},");
        }

        // UpdateFrom
        sb.AppendLine($$"""
                    };
                }

                public static void UpdateFrom(this {{entityName}} entity, Update{{entityName}}Dto dto)
                {
            """);

        foreach (var prop in properties.Where(p => !p.ExcludeFromUpdateDto))
        {
            sb.AppendLine($"        entity.{prop.Name} = dto.{prop.Name};");
        }

        sb.AppendLine("""
                }
            }
            """);

        return sb.ToString();
    }

    private static string ToKebabCase(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        var sb = new StringBuilder();
        sb.Append(char.ToLower(input[0]));

        for (var i = 1; i < input.Length; i++)
        {
            if (char.IsUpper(input[i]))
            {
                sb.Append('-');
                sb.Append(char.ToLower(input[i]));
            }
            else
            {
                sb.Append(input[i]);
            }
        }

        return sb.ToString();
    }

    private readonly record struct InterfaceInfo(
        string InterfaceName,
        string EntityName,
        string EntityNamespace,
        ControllerConfig Config,
        ImmutableArray<MethodInfo> Methods,
        MethodInfo? KeyMethod,
        ImmutableArray<string> RouteKeys,
        bool IsKeyKnown,
        ImmutableArray<EntityPropertyInfo> EntityProperties);

    private readonly record struct ControllerConfig(
        string? Route,
        bool AuthRequired,
        string? ParentRoute);

    private readonly record struct MethodInfo(
        string Name,
        string ActionName,
        bool IsGenericOrByReference,
        ImmutableArray<ParameterInfo> Parameters,
        ReturnTypeInfo ReturnType)
    {
        /// <summary>
        ///     The parameters the request has to supply.
        /// </summary>
        public IEnumerable<ParameterInfo> Inputs
            => Parameters.Where(p => !p.IsCancellationToken);
    }

    private readonly record struct ParameterInfo(
        string Name,
        string FullTypeName,
        bool IsComplexType,
        bool IsEntity,
        bool IsCancellationToken);

    /// <summary>
    ///     What a method returns, without the task around it. <see cref="TypeName" /> is <c>null</c> when it returns nothing.
    /// </summary>
    private readonly record struct ReturnTypeInfo(
        bool IsCollection,
        bool IsEntity,
        bool IsNullable,
        bool IsBool,
        bool IsAwaitable,
        string? TypeName);

    private readonly record struct EntityPropertyInfo(
        string Name,
        string TypeName,
        bool IsNavigationProperty,
        bool HasPublicSetter,
        bool ExcludeFromCreateDto,
        bool ExcludeFromUpdateDto);
}
