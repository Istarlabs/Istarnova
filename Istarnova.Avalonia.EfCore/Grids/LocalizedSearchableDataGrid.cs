#region "Header"

// File: LocalizedSearchableDataGrid.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Istarnova.Avalonia.Grids;

#endregion

namespace Istarnova.Avalonia.EfCore.Grids;

/// <summary>
///     A <see cref="LocalizedDataGrid" /> over a <see cref="RepositoryList{TEntity}" />, with a search box when the
///     repository can search and an error line when a load failed: the desktop counterpart of Blazor's
///     <c>LocalizedSearchableDataGrid</c>.
/// </summary>
public sealed class LocalizedSearchableDataGrid : UserControl
{
    #region "Fields"

    /// <summary>
    ///     The key the column layout is remembered under, as on <see cref="LocalizedDataGrid.LayoutKey" />.
    /// </summary>
    public static readonly StyledProperty<string?> LayoutKeyProperty =
        LocalizedDataGrid.LayoutKeyProperty.AddOwner<LocalizedSearchableDataGrid>();

    /// <summary>
    ///     The search box's placeholder; "Search" in the current language when not set.
    /// </summary>
    public static readonly StyledProperty<string?> PlaceholderProperty =
        AvaloniaProperty.Register<LocalizedSearchableDataGrid, string?>(nameof(Placeholder));

    /// <summary>
    ///     The rows, their search term and their state.
    /// </summary>
    public static readonly StyledProperty<IRepositoryList?> SourceProperty =
        AvaloniaProperty.Register<LocalizedSearchableDataGrid, IRepositoryList?>(nameof(Source));

    private readonly TextBlock _error = new() { Foreground = Brushes.IndianRed, TextWrapping = TextWrapping.Wrap };

    private readonly LocalizedDataGrid _grid = new();

    private readonly TextBox _search = new() { Margin = new(0.0, 0.0, 0.0, 8.0) };

    #endregion

    #region "Constructor"

    /// <summary>
    ///     Builds the search box, the error line and the grid.
    /// </summary>
    public LocalizedSearchableDataGrid()
    {
        _grid[!LocalizedDataGrid.LayoutKeyProperty] = this[!LayoutKeyProperty];

        DockPanel.SetDock(_search, Dock.Top);
        DockPanel.SetDock(_error, Dock.Top);
        Content = new DockPanel { Children = { _search, _error, _grid } };
        Update();
    }

    #endregion

    #region "Properties"

    /// <summary>
    ///     The grid's columns, filled from XAML as on a plain grid.
    /// </summary>
    public ObservableCollection<DataGridColumn> Columns
        => _grid.Columns;

    /// <summary>
    ///     The grid inside, for what this control does not pass on.
    /// </summary>
    public LocalizedDataGrid Grid
        => _grid;

    /// <summary>
    ///     The key the column layout is remembered under.
    /// </summary>
    public string? LayoutKey
    {
        get => GetValue(LayoutKeyProperty);
        set => SetValue(LayoutKeyProperty, value);
    }

    /// <summary>
    ///     The search box's placeholder.
    /// </summary>
    public string? Placeholder
    {
        get => GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>
    ///     The rows, their search term and their state.
    /// </summary>
    public IRepositoryList? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    #endregion

    #region "Methods"

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SourceProperty)
        {
            Bind(change.GetNewValue<IRepositoryList?>());
        }
        else if (change.Property == PlaceholderProperty)
        {
            Update();
        }
    }

    private void Bind(IRepositoryList? source)
    {
        _grid.Bind(LocalizedDataGrid.ItemsProperty, From(nameof(IRepositoryList.Items)));
        _grid.Bind(LocalizedDataGrid.LoadingProperty, From(nameof(IRepositoryList.IsLoading)));
        _grid.Bind(LocalizedDataGrid.EmptyMessageProperty, From(nameof(IRepositoryList.EmptyStateMessage)));
        _error.Bind(TextBlock.TextProperty, From(nameof(IRepositoryList.ErrorMessage)));
        _error.Bind(IsVisibleProperty, new ReflectionBinding(nameof(IRepositoryList.ErrorMessage))
        {
            Source = source,
            Converter = StringConverters.IsNotNullOrEmpty,
            FallbackValue = false
        });

        // The query runs once the user stops typing, not on every key.
        _search.Bind(TextBox.TextProperty, new ReflectionBinding(nameof(IRepositoryList.SearchTerm))
        {
            Source = source,
            Mode = BindingMode.TwoWay,
            Delay = 300
        });
        Update();

        ReflectionBinding From(string path)
            => new(path) { Source = source };
    }

    private void Update()
    {
        _search.IsVisible = Source?.CanSearch == true;
        _search.PlaceholderText = Placeholder ?? ComponentResources.SearchPlaceholder;
    }

    #endregion
}
