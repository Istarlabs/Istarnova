#region "Header"

// File: TypedUnionAttribute.cs
// Created 2026/12/26
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.SourceGenerator.Attributes.Common.Unions;

/// <summary>
///     Makes a partial struct a C# union that keeps a value type in a field of its own type instead of boxing it. Every public
///     partial constructor with one parameter is a case (<c>public partial Outcome(T value);</c>); the generator writes the rest.
///     Worth it for cases that are value types: with classes only, the built-in <c>union</c> does the same and is smaller.
/// </summary>
[AttributeUsage(AttributeTargets.Struct)]
public sealed class TypedUnionAttribute : Attribute;
