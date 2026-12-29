#region "Header"

// File: ArrayExportRow.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.SourceGenerator.Attributes.Data.FileExporter;

#endregion

namespace Istarnova.Tests.SourceGenerator.Export;

// The only property on purpose: DataRowCollection.Add takes a lone string[] for the values of the whole row.
[FileExportable]
public class ArrayExportRow
{
    public string[]? Tags { get; set; }
}
