#region "Header"

// File: InternalEnum.cs
// Created 2026/12/26
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.SourceGenerator.Attributes.Common.Enums;
using NetEscapades.EnumGenerators;

#endregion

namespace Istarnova.Tests.SourceGenerator.Enums;

[EnumExtensions]
[EnumExtras]
internal enum InternalEnum
{
    First = 1,
    Second = 2,
}
