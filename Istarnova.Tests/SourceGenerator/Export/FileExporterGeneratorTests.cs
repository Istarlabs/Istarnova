#region "Header"

// File: FileExporterGeneratorTests.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Tests.SourceGenerator.Export;

public class FileExporterGeneratorTests
{
    [Fact]
    public void GetExportColumns_ShouldKeepTheColumnName_WhenItContainsSpecialCharacters()
    {
        // Act
        var columns = SpecialCharacterExportRowFileExporter.GetExportColumns();

        // Assert
        columns.Select(column => column.Name).Should().Equal(SpecialCharacterExportRow.ColumnName, nameof(SpecialCharacterExportRow.Number));
    }

    [Fact]
    public void ToDataTable_ShouldFillEveryColumn_WhenAColumnNameContainsSpecialCharacters()
    {
        // Act
        var table = SpecialCharacterExportRowFileExporter.ToDataTable([new() { Text = "first", Number = 7 }]);

        // Assert
        table.Rows.Count.Should().Be(1);
        table.Rows[0][SpecialCharacterExportRow.ColumnName].Should().Be("first");
        table.Rows[0][nameof(SpecialCharacterExportRow.Number)].Should().Be(7);
    }
}
