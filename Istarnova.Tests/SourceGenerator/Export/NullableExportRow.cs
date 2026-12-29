#region "Header"

// File: NullableExportRow.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.SourceGenerator.Attributes.Data.FileExporter;

#endregion

namespace Istarnova.Tests.SourceGenerator.Export;

[FileExportable]
public class NullableExportRow
{
    public int Id { get; set; }

    public int? Amount { get; set; }

    public DateTime? Date { get; set; }

    public string? Text { get; set; }
}
