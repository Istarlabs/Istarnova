#region "Header"

// File: EnumExtrasAttributeOfT.cs
// Created 2026/12/26
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.SourceGenerator.Attributes.Common.Enums;

/// <summary>
///     <see cref="EnumExtrasAttribute" /> for an enum of another assembly: <c>[assembly: EnumExtras&lt;HttpStatusCode&gt;]</c>.
///     Requires <c>[assembly: EnumExtensions&lt;HttpStatusCode&gt;]</c> (NetEscapades) in the same assembly, which also decides the
///     name, the namespace and the visibility of the class; in a library, its <c>IsInternal = true</c> keeps the class from
///     clashing with the one of a project that does the same.
/// </summary>
/// <typeparam name="TEnum">The enum to generate the extensions for.</typeparam>
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class EnumExtrasAttribute<TEnum> : EnumExtrasAttribute
    where TEnum : struct, Enum;
