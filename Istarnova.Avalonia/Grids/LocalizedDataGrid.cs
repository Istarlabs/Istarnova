#region "Header"

// File: LocalizedDataGrid.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;

#endregion

namespace Istarnova.Avalonia.Grids;

/// <summary>
///     Avalonia's DataGrid with FluentUI's <c>LocalizedDataGrid</c> members: <see cref="Items" />, a text while empty
///     (<see cref="EmptyMessage" />, "No data" in the current language by default) or loading (<see cref="Loading" />),
///     columns the user hides through the header's context menu (<see cref="HiddenColumns" />), natural-order columns
///     (<see cref="NaturalSortProperty" />), and a layout remembered across starts (<see cref="LayoutKey" />).
/// </summary>
public class LocalizedDataGrid : DataGrid
{
    #region "Fields"

    /// <summary>
    ///     Whether the header's context menu lets the user hide columns that have a key.
    /// </summary>
    public static readonly StyledProperty<bool> CanHideColumnsProperty =
        AvaloniaProperty.Register<LocalizedDataGrid, bool>(nameof(CanHideColumns), true);

    /// <summary>
    ///     A column's key, which names it in <see cref="HiddenColumns" /> and a remembered layout; a column without one
    ///     always shows. A text <see cref="DataGridColumn.Tag" /> serves as the key too.
    /// </summary>
    public static readonly AttachedProperty<string?> ColumnKeyProperty =
        AvaloniaProperty.RegisterAttached<LocalizedDataGrid, DataGridColumn, string?>("ColumnKey");

    /// <summary>
    ///     What shows while the grid has no rows, in place of <see cref="EmptyMessage" />.
    /// </summary>
    public static readonly StyledProperty<object?> EmptyContentProperty =
        AvaloniaProperty.Register<LocalizedDataGrid, object?>(nameof(EmptyContent));

    /// <summary>
    ///     The text while the grid has no rows; "No data" in the current language when not set.
    /// </summary>
    public static readonly StyledProperty<string?> EmptyMessageProperty =
        AvaloniaProperty.Register<LocalizedDataGrid, string?>(nameof(EmptyMessage));

    /// <summary>
    ///     The keys of the hidden columns, bound both ways by default.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<string>> HiddenColumnsProperty =
        AvaloniaProperty.Register<LocalizedDataGrid, IReadOnlyList<string>>(
            nameof(HiddenColumns),
            [],
            defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    ///     The rows, as FluentUI names them; the same as <see cref="DataGrid.ItemsSource" />.
    /// </summary>
    public static readonly StyledProperty<IEnumerable?> ItemsProperty =
        AvaloniaProperty.Register<LocalizedDataGrid, IEnumerable?>(nameof(Items));

    /// <summary>
    ///     The grid's name in the <see cref="LayoutMemory" />; its layout is not remembered when empty.
    /// </summary>
    public static readonly StyledProperty<string?> LayoutKeyProperty =
        AvaloniaProperty.Register<LocalizedDataGrid, string?>(nameof(LayoutKey));

    /// <summary>
    ///     Where the layout is remembered; <see cref="GridLayoutMemory.Shared" /> when not set.
    /// </summary>
    public static readonly StyledProperty<GridLayoutMemory?> LayoutMemoryProperty =
        AvaloniaProperty.Register<LocalizedDataGrid, GridLayoutMemory?>(nameof(LayoutMemory));

    /// <summary>
    ///     Whether the rows are being loaded; <see cref="LoadingContent" /> shows meanwhile.
    /// </summary>
    public static readonly StyledProperty<bool> LoadingProperty =
        AvaloniaProperty.Register<LocalizedDataGrid, bool>(nameof(Loading));

    /// <summary>
    ///     What shows while loading; "Loading…" in the current language by default.
    /// </summary>
    public static readonly StyledProperty<object?> LoadingContentProperty =
        AvaloniaProperty.Register<LocalizedDataGrid, object?>(nameof(LoadingContent));

    /// <summary>
    ///     Whether a column sorts in natural order ("Episode 2" before "Episode 10") by its
    ///     <see cref="DataGridColumn.SortMemberPath" />.
    /// </summary>
    public static readonly AttachedProperty<bool> NaturalSortProperty =
        AvaloniaProperty.RegisterAttached<LocalizedDataGrid, DataGridColumn, bool>("NaturalSort");

    private readonly ContentPresenter _overlay = new()
    {
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
        IsHitTestVisible = false,
        Opacity = 0.7
    };

    private INotifyCollectionChanged? _observed;

    private string? _sortColumn;

    private bool _sortDescending;

    #endregion

    #region "Constructor"

    static LocalizedDataGrid()
        => NaturalSortProperty.Changed.AddClassHandler<DataGridColumn>((column, change) =>
            column.CustomSortComparer = change.NewValue is true
                ? new NaturalSortComparer(column)
                : null);

    /// <summary>
    ///     Makes the grid.
    /// </summary>
    public LocalizedDataGrid()
    {
        SetValue(AdornerLayer.AdornerProperty, _overlay);
        Columns.CollectionChanged += (_, args) => OnColumnsChanged(args);
        Sorting += (_, args) => OnSorting(args.Column);
        UpdateOverlay();
    }

    #endregion

    #region "Properties"

    /// <summary>
    ///     Whether the header's context menu lets the user hide columns.
    /// </summary>
    public bool CanHideColumns
    {
        get => GetValue(CanHideColumnsProperty);
        set => SetValue(CanHideColumnsProperty, value);
    }

    /// <summary>
    ///     What shows while the grid has no rows.
    /// </summary>
    public object? EmptyContent
    {
        get => GetValue(EmptyContentProperty);
        set => SetValue(EmptyContentProperty, value);
    }

    /// <summary>
    ///     The text while the grid has no rows.
    /// </summary>
    public string? EmptyMessage
    {
        get => GetValue(EmptyMessageProperty);
        set => SetValue(EmptyMessageProperty, value);
    }

    /// <summary>
    ///     The keys of the hidden columns.
    /// </summary>
    public IReadOnlyList<string> HiddenColumns
    {
        get => GetValue(HiddenColumnsProperty);
        set => SetValue(HiddenColumnsProperty, value);
    }

    /// <summary>
    ///     The rows.
    /// </summary>
    public IEnumerable? Items
    {
        get => GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    /// <summary>
    ///     The grid's name in the layout memory.
    /// </summary>
    public string? LayoutKey
    {
        get => GetValue(LayoutKeyProperty);
        set => SetValue(LayoutKeyProperty, value);
    }

    /// <summary>
    ///     Where the layout is remembered.
    /// </summary>
    public GridLayoutMemory? LayoutMemory
    {
        get => GetValue(LayoutMemoryProperty);
        set => SetValue(LayoutMemoryProperty, value);
    }

    /// <summary>
    ///     Whether the rows are being loaded.
    /// </summary>
    public bool Loading
    {
        get => GetValue(LoadingProperty);
        set => SetValue(LoadingProperty, value);
    }

    /// <summary>
    ///     What shows while loading.
    /// </summary>
    public object? LoadingContent
    {
        get => GetValue(LoadingContentProperty);
        set => SetValue(LoadingContentProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(DataGrid);

    private GridLayoutMemory? Memory
        => LayoutMemory ?? GridLayoutMemory.Shared;

    #endregion

    #region "Methods"

    /// <summary>
    ///     The key of a column; null for one that has none.
    /// </summary>
    public static string? GetColumnKey(DataGridColumn column)
        => column.GetValue(ColumnKeyProperty) ?? column.Tag as string;

    /// <summary>
    ///     Gives a column its key.
    /// </summary>
    public static void SetColumnKey(DataGridColumn column, string? key)
        => column.SetValue(ColumnKeyProperty, key);

    /// <summary>
    ///     Whether a column sorts in natural order.
    /// </summary>
    public static bool GetNaturalSort(DataGridColumn column)
        => column.GetValue(NaturalSortProperty);

    /// <summary>
    ///     Lets a column sort in natural order.
    /// </summary>
    public static void SetNaturalSort(DataGridColumn column, bool value)
        => column.SetValue(NaturalSortProperty, value);

    /// <summary>
    ///     How the grid is arranged now.
    /// </summary>
    public GridLayout CaptureLayout()
    {
        var keyed = KeyedColumns().ToList();

        return new()
        {
            HiddenColumns = [.. keyed.Where(entry => !entry.Column.IsVisible).Select(entry => entry.Key)],
            Order = [.. keyed.OrderBy(entry => entry.Column.DisplayIndex).Select(entry => entry.Key)],
            Widths = keyed
                .Where(entry => entry.Column.Width.UnitType == DataGridLengthUnitType.Pixel)
                .ToDictionary(entry => entry.Key, entry => entry.Column.Width.Value),
            SortColumn = _sortColumn,
            SortDescending = _sortDescending
        };
    }

    /// <summary>
    ///     Arranges the grid as <paramref name="layout" /> says; keys it does not know are left alone.
    /// </summary>
    public void ApplyLayout(GridLayout layout)
    {
        var columns = KeyedColumns().ToDictionary(entry => entry.Key, entry => entry.Column);
        var index = 0;

        foreach (var key in layout.Order.Where(columns.ContainsKey))
        {
            columns[key].DisplayIndex = Math.Min(index++, Columns.Count - 1);
        }

        foreach (var (key, width) in layout.Widths)
        {
            if (columns.TryGetValue(key, out var column) && width > 0.0)
            {
                column.Width = new(width);
            }
        }

        HiddenColumns = layout.HiddenColumns;

        if (layout.SortColumn is { } sortKey && columns.TryGetValue(sortKey, out var sorted))
        {
            // Set after sorting: should Sort raise Sorting, that would turn the remembered direction around.
            sorted.Sort(layout.SortDescending ? ListSortDirection.Descending : ListSortDirection.Ascending);
            _sortColumn = sortKey;
            _sortDescending = layout.SortDescending;
        }
    }

    /// <summary>
    ///     The columns that can be hidden, for a settings page; apply the choice through <see cref="HiddenColumns" />.
    /// </summary>
    public IReadOnlyList<ColumnOption> ColumnOptions()
        => [.. KeyedColumns().Select(entry => new ColumnOption(entry.Key, HeaderText(entry.Column), entry.Column.IsVisible))];

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (LayoutKey is { Length: > 0 } key && Memory?.Recall(key) is { } layout)
        {
            ApplyLayout(layout);
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (LayoutKey is { Length: > 0 } key)
        {
            Memory?.Remember(key, CaptureLayout());
        }

        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ItemsProperty)
        {
            ItemsSource = Items;
        }
        else if (change.Property == ItemsSourceProperty)
        {
            Observe(ItemsSource);
            UpdateOverlay();
        }
        else if (change.Property == HiddenColumnsProperty)
        {
            ApplyHiddenColumns();
        }
        else if (change.Property == LoadingProperty || change.Property == LoadingContentProperty ||
                 change.Property == EmptyContentProperty || change.Property == EmptyMessageProperty)
        {
            UpdateOverlay();
        }
    }

    private static string HeaderText(DataGridColumn column)
        => column.Header?.ToString() ?? string.Empty;

    private void ApplyHiddenColumns()
    {
        var hidden = HiddenColumns;

        foreach (var (key, column) in KeyedColumns())
        {
            column.IsVisible = !hidden.Contains(key);
        }
    }

    private IEnumerable<(string Key, DataGridColumn Column)> KeyedColumns()
        => Columns
            .Select(column => (Key: GetColumnKey(column), Column: column))
            .Where(entry => entry.Key is not null)
            .Select(entry => (entry.Key!, entry.Column));

    private void Observe(IEnumerable? items)
    {
        if (_observed is not null)
        {
            _observed.CollectionChanged -= OnItemsChanged;
        }

        _observed = items as INotifyCollectionChanged;

        if (_observed is not null)
        {
            _observed.CollectionChanged += OnItemsChanged;
        }
    }

    private void OnColumnsChanged(NotifyCollectionChangedEventArgs args)
    {
        foreach (var column in args.NewItems?.OfType<DataGridColumn>() ?? [])
        {
            column.HeaderPointerReleased += (_, pointer) =>
            {
                if (pointer.InitialPressMouseButton == MouseButton.Right)
                {
                    ShowColumnMenu();
                }
            };
        }

        ApplyHiddenColumns();
    }

    private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        => UpdateOverlay();

    private void OnSorting(DataGridColumn column)
    {
        // The grid sorts a column ascending first and turns the direction on every further click; it does not say so.
        var key = GetColumnKey(column);
        _sortDescending = key is not null && key == _sortColumn && !_sortDescending;
        _sortColumn = key;
    }

    private void ShowColumnMenu()
    {
        if (!CanHideColumns)
        {
            return;
        }

        var items = new List<Control> { new MenuItem { Header = ComponentResources.GridColumns, IsEnabled = false } };

        foreach (var (key, column) in KeyedColumns())
        {
            var item = new MenuItem
            {
                Header = HeaderText(column),
                ToggleType = MenuItemToggleType.CheckBox,
                IsChecked = column.IsVisible
            };
            item.Click += (_, _) => ToggleColumn(key);
            items.Add(item);
        }

        if (items.Count > 1)
        {
            new ContextMenu { ItemsSource = items }.Open(this);
        }
    }

    private void ToggleColumn(string key)
    {
        var hidden = HiddenColumns.ToList();

        if (!hidden.Remove(key))
        {
            hidden.Add(key);
        }

        // One column always stays, so the grid never ends up without any.
        if (KeyedColumns().Any(entry => !hidden.Contains(entry.Key)) || Columns.Count > KeyedColumns().Count())
        {
            HiddenColumns = hidden;
        }
    }

    private void UpdateOverlay()
    {
        var empty = ItemsSource is null || !ItemsSource.GetEnumerator().MoveNext();

        _overlay.Content = Loading
            ? LoadingContent ?? ComponentResources.LoadingText
            : EmptyContent ?? EmptyMessage ?? ComponentResources.NoDataText;
        _overlay.IsVisible = Loading || empty;
    }

    #endregion
}
