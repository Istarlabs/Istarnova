#region "Header"

// File: SpecialCharacterExportRow.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Data.FileExporter;
using Istarnova.SourceGenerator.Attributes.Data.FileExporter;

#endregion

namespace Istarnova.Tests.SourceGenerator.Export;

// The column name used to be copied into the generated string literal as it is, which did not compile.
[FileExportable]
public class SpecialCharacterExportRow
{
    public const string ColumnName = "A \"quoted\" back\\slash\nand {braces}";

    [ColumnHeader(ColumnName)]
    public string Text { get; set; } = string.Empty;

    public int Number { get; set; }
}
