#region "Header"

// File: FileExporterGeneratorTests.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Text;
using Istarnova.Data.FileExporter;

#endregion

namespace Istarnova.Tests.SourceGenerator.Export;

public class FileExporterGeneratorTests
{
    [Fact]
    public async Task ExportOptimizedAsync_ShouldLeaveTheCellEmpty_WhenAValueIsNull()
    {
        // Arrange
        IReadOnlyList<NullableExportRow> rows = [new() { Id = 1 }, new() { Id = 2, Amount = 0, Date = new(2026, 12, 29), Text = "text" }];

        // Act
        var generated = Encoding.UTF8.GetString(await FileExporter.ExportOptimizedAsync(rows, CsvSeparator.Comma));
        var reflected = Encoding.UTF8.GetString(await FileExporter.ExportAsync(rows, CsvSeparator.Comma));

        // Assert
        generated.Split("\r\n")[1].Should().Be("1,,,");
        generated.Should().Be(reflected);
    }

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
