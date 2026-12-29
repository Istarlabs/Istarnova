#region "Header"

// File: SpecialCharacterEnum.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.ComponentModel;
using Istarnova.SourceGenerator.Attributes.Common.Enums;
using NetEscapades.EnumGenerators;

#endregion

namespace Istarnova.Tests.SourceGenerator.Enums;

[EnumExtensions]
[EnumExtras]
public enum SpecialCharacterEnum
{
    [Description("A \"quoted\" back\\slash\nand {braces}")]
    Special = 0,
}
