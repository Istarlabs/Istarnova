#region "Header"

// File: LocalizedDataGridTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Istarnova.Avalonia.Grids;
using Istarnova.IO.Settings;
using Istarnova.Tests.BlazorFluentUI;

#endregion

namespace Istarnova.Tests.Avalonia.Grids;

public sealed class LocalizedDataGridTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("istarnova-grids-").FullName;

    public void Dispose()
        => Directory.Delete(_folder, recursive: true);

    [Fact]
    public Task Overlay_ShouldSayNoData_UntilRowsArrive_AndLoadingWhileLoading()
        => HeadlessSession.RunAsync(() =>
        {
            using var _ = new CultureScope("de");
            var rows = new ObservableCollection<GridRow>();
            var grid = new LocalizedDataGrid { Items = rows };
            var overlay = (ContentPresenter)grid.GetValue(AdornerLayer.AdornerProperty)!;

            overlay.IsVisible.Should().BeTrue();
            overlay.Content.Should().Be("Keine Daten vorhanden");

            grid.Loading = true;
            overlay.Content.Should().Be("Daten werden geladen...");

            grid.Loading = false;
            rows.Add(new("a", 1L));
            overlay.IsVisible.Should().BeFalse();
            grid.ItemsSource.Should().BeSameAs(rows);
        });

    [Fact]
    public Task HiddenColumns_ShouldHideKeyedColumns_AndListThemForASettingsPage()
        => HeadlessSession.RunAsync(() =>
        {
            var grid = Create();

            grid.HiddenColumns = ["size"];

            grid.Columns[1].IsVisible.Should().BeFalse();
            grid.Columns[2].IsVisible.Should().BeTrue("a column without a key always shows");
            grid.ColumnOptions().Select(option => (option.Key, option.Label, option.IsVisible))
                .Should().Equal(("name", "Name", true), ("size", "Size", false));
        });

    [Fact]
    public Task Layout_ShouldRoundTripThroughTheMemory()
        => HeadlessSession.RunAsync(() =>
        {
            var memory = new GridLayoutMemory(new JsonSettingsStore<GridLayouts>(
                Path.Combine(_folder, "grids.json"), GridLayoutJsonContext.Default.GridLayouts));
            var grid = Create();
            grid.Columns[1].Width = new(120.0);
            grid.HiddenColumns = ["name"];
            memory.Remember("torrents", grid.CaptureLayout());

            var reloaded = new GridLayoutMemory(new JsonSettingsStore<GridLayouts>(
                Path.Combine(_folder, "grids.json"), GridLayoutJsonContext.Default.GridLayouts));
            var restored = Create();
            restored.ApplyLayout(reloaded.Recall("torrents")!);

            restored.Columns[1].Width.Value.Should().Be(120.0);
            restored.HiddenColumns.Should().Equal("name");
            reloaded.Recall("other").Should().BeNull();
        });

    [Fact]
    public Task NaturalSort_ShouldOrderByTheSortMemberPath_Naturally()
        => HeadlessSession.RunAsync(() =>
        {
            var grid = Create();
            var comparer = grid.Columns[0].CustomSortComparer.Should().NotBeNull().And.BeAssignableTo<IComparer>().Subject;
            GridRow[] rows = [new("Episode 10", 0L), new("Episode 2", 0L)];

            Array.Sort(rows, comparer);

            rows.Select(row => row.Name).Should().Equal("Episode 2", "Episode 10");
        });

    private static LocalizedDataGrid Create()
    {
        var name = new DataGridTextColumn { Header = "Name", Binding = new ReflectionBinding(nameof(GridRow.Name)) };
        var size = new DataGridTextColumn { Header = "Size", Tag = "size", Binding = new ReflectionBinding(nameof(GridRow.Size)) };
        var plain = new DataGridTextColumn { Header = "Plain" };
        LocalizedDataGrid.SetColumnKey(name, "name");
        LocalizedDataGrid.SetNaturalSort(name, true);
        name.SortMemberPath = nameof(GridRow.Name);

        var grid = new LocalizedDataGrid();
        grid.Columns.Add(name);
        grid.Columns.Add(size);
        grid.Columns.Add(plain);

        return grid;
    }
}
