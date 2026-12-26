#region "Header"

// File: TypedOverlap.cs
// Created 2026/12/26
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.SourceGenerator.Attributes.Common.Unions;

#endregion

namespace Istarnova.Tests.SourceGenerator.Unions;

[TypedUnion]
public readonly partial record struct TypedOverlap
{
    public partial TypedOverlap(IFormattable value);
    public partial TypedOverlap(int value);
    public partial TypedOverlap(DayOfWeek value);
}
