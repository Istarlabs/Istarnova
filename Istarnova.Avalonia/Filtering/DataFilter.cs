#region "Header"

// File: DataFilter.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Globalization;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Istarnova.Filtering;

#endregion

namespace Istarnova.Avalonia.Filtering;

/// <summary>
///     A button that opens a panel where conditions are added and removed, as FluentUI's <c>DataFilter</c>. It only
///     edits the <see cref="FilterSet" />; the caller applies it (<see cref="Istarnova.Filtering.FilterSet.Apply{TItem}" />)
///     on <see cref="Changed" /> or through <see cref="ChangedCommand" />, and says how many items remain.
/// </summary>
public sealed class DataFilter : UserControl
{
    #region "Fields"

    /// <summary>
    ///     Runs after every change of the conditions.
    /// </summary>
    public static readonly StyledProperty<ICommand?> ChangedCommandProperty =
        AvaloniaProperty.Register<DataFilter, ICommand?>(nameof(ChangedCommand));

    /// <summary>
    ///     The conditions; the control edits this instance.
    /// </summary>
    public static readonly StyledProperty<FilterSet> FilterSetProperty =
        AvaloniaProperty.Register<DataFilter, FilterSet>(nameof(FilterSet), new());

    /// <summary>
    ///     What can be filtered on: the <see cref="FilterProperty{TItem}" />s of the items.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<IFilterProperty>> PropertiesProperty =
        AvaloniaProperty.Register<DataFilter, IReadOnlyList<IFilterProperty>>(nameof(Properties), []);

    /// <summary>
    ///     How many items pass the conditions.
    /// </summary>
    public static readonly StyledProperty<int> ShownCountProperty =
        AvaloniaProperty.Register<DataFilter, int>(nameof(ShownCount));

    /// <summary>
    ///     How many items there are without any condition.
    /// </summary>
    public static readonly StyledProperty<int> TotalCountProperty =
        AvaloniaProperty.Register<DataFilter, int>(nameof(TotalCount));

    private readonly StackPanel _panel = new() { Spacing = 8.0, Margin = new(4.0), MinWidth = 480.0 };

    private readonly TextBlock _shown = new() { Opacity = 0.7, VerticalAlignment = VerticalAlignment.Center };

    #endregion

    #region "Constructor"

    /// <summary>
    ///     Builds the button and its panel.
    /// </summary>
    public DataFilter()
    {
        var flyout = new Flyout { Content = _panel, Placement = PlacementMode.BottomEdgeAlignedLeft };
        flyout.Opening += (_, _) =>
        {
            if (FilterSet.Rules.Count == 0 && Properties.Count > 0)
            {
                AddRule();
            }

            Rebuild();
        };

        Content = new Button { Content = FilterResources.Filter, Flyout = flyout };
    }

    #endregion

    #region "Events"

    /// <summary>
    ///     Raised after every change of the conditions, so the caller applies them again.
    /// </summary>
    public event EventHandler? Changed;

    #endregion

    #region "Properties"

    /// <summary>
    ///     Runs after every change of the conditions.
    /// </summary>
    public ICommand? ChangedCommand
    {
        get => GetValue(ChangedCommandProperty);
        set => SetValue(ChangedCommandProperty, value);
    }

    /// <summary>
    ///     The conditions.
    /// </summary>
    public FilterSet FilterSet
    {
        get => GetValue(FilterSetProperty);
        set => SetValue(FilterSetProperty, value);
    }

    /// <summary>
    ///     What can be filtered on.
    /// </summary>
    public IReadOnlyList<IFilterProperty> Properties
    {
        get => GetValue(PropertiesProperty);
        set => SetValue(PropertiesProperty, value);
    }

    /// <summary>
    ///     How many items pass the conditions.
    /// </summary>
    public int ShownCount
    {
        get => GetValue(ShownCountProperty);
        set => SetValue(ShownCountProperty, value);
    }

    /// <summary>
    ///     How many items there are without any condition.
    /// </summary>
    public int TotalCount
    {
        get => GetValue(TotalCountProperty);
        set => SetValue(TotalCountProperty, value);
    }

    #endregion

    #region "Methods"

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ShownCountProperty || change.Property == TotalCountProperty)
        {
            UpdateShown();
        }
    }

    private void AddRule()
    {
        var property = Properties[0];

        FilterSet.Rules.Add(new() { Property = property.Name, Operator = FilterOperators.For(property.Kind)[0] });
    }

    private void OnChanged()
    {
        Changed?.Invoke(this, EventArgs.Empty);

        if (ChangedCommand is { } command && command.CanExecute(null))
        {
            command.Execute(null);
        }
    }

    private IFilterProperty PropertyOf(FilterRule rule)
        => Properties.FirstOrDefault(property => property.Name == rule.Property) ?? Properties[0];

    private void Rebuild()
    {
        _panel.Children.Clear();

        if (Properties.Count == 0)
        {
            return;
        }

        var match = new ComboBox
        {
            ItemsSource = new[] { FilterResources.MatchAll, FilterResources.MatchAny },
            SelectedIndex = FilterSet.MatchAny ? 1 : 0
        };
        match.SelectionChanged += (_, _) =>
        {
            FilterSet.MatchAny = match.SelectedIndex == 1;
            OnChanged();
        };
        _panel.Children.Add(Row(new TextBlock { Text = FilterResources.Match, VerticalAlignment = VerticalAlignment.Center }, match));

        foreach (var rule in FilterSet.Rules.ToList())
        {
            _panel.Children.Add(RuleRow(rule));
        }

        var add = new Button { Content = FilterResources.AddCondition };
        add.Click += (_, _) =>
        {
            AddRule();
            OnChanged();
            Rebuild();
        };

        var clear = new Button { Content = FilterResources.Clear };
        clear.Click += (_, _) =>
        {
            FilterSet.Rules.Clear();
            OnChanged();
            Rebuild();
        };

        UpdateShown();
        _panel.Children.Add(Row(add, clear, _shown));
    }

    private static StackPanel Row(params Control[] controls)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8.0 };
        row.Children.AddRange(controls);

        return row;
    }

    private StackPanel RuleRow(FilterRule rule)
    {
        var property = PropertyOf(rule);
        var row = Row();

        var properties = new ComboBox
        {
            MinWidth = 150.0,
            ItemsSource = Properties.Select(entry => entry.Title).ToList(),
            SelectedIndex = Properties.ToList().IndexOf(property)
        };
        properties.SelectionChanged += (_, _) =>
        {
            if (properties.SelectedIndex < 0 || Properties[properties.SelectedIndex] is not { } chosen ||
                chosen.Name == rule.Property)
            {
                return;
            }

            rule.Property = chosen.Name;
            rule.Operator = FilterOperators.For(chosen.Kind)[0];
            rule.Text = null;
            rule.Number = null;
            rule.Date = null;
            OnChanged();
            Rebuild();
        };
        row.Children.Add(properties);
        row.Children.Add(FilterEditors.Operator(property.Kind, rule, () =>
        {
            OnChanged();
            Rebuild();
        }));

        if (FilterEditors.Value(property.Kind, rule, OnChanged) is { } value)
        {
            row.Children.Add(value);
        }

        var remove = new Button { Content = "✕" };
        ToolTip.SetTip(remove, FilterResources.RemoveCondition);
        remove.Click += (_, _) =>
        {
            FilterSet.Rules.Remove(rule);
            OnChanged();
            Rebuild();
        };
        row.Children.Add(remove);

        return row;
    }

    private void UpdateShown()
        => _shown.Text = string.Format(CultureInfo.CurrentCulture, FilterResources.Shown, ShownCount, TotalCount);

    #endregion
}
