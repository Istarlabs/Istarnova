#region "Header"

// File: ColumnFilter.cs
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
///     A filter button for one column's header, as FluentUI's <c>ColumnFilter</c>: an operator and a value in a flyout. It
///     edits one rule of the shared <see cref="FilterSet" />, so what is set here also shows in a
///     <see cref="DataFilter" /> on the same set. Where the set holds several rules for the column, it edits the first.
/// </summary>
public sealed class ColumnFilter : UserControl
{
    #region "Fields"

    /// <summary>
    ///     Runs after every change of the rule.
    /// </summary>
    public static readonly StyledProperty<ICommand?> ChangedCommandProperty =
        AvaloniaProperty.Register<ColumnFilter, ICommand?>(nameof(ChangedCommand));

    /// <summary>
    ///     The conditions; the control edits this instance.
    /// </summary>
    public static readonly StyledProperty<FilterSet> FilterSetProperty =
        AvaloniaProperty.Register<ColumnFilter, FilterSet>(nameof(FilterSet), new());

    /// <summary>
    ///     The column: its name in the rules, its title and what it holds.
    /// </summary>
    public static readonly StyledProperty<IFilterProperty?> PropertyProperty =
        AvaloniaProperty.Register<ColumnFilter, IFilterProperty?>(nameof(Property));

    private readonly Button _button = new() { Content = "⏷", Padding = new(4.0, 0.0) };

    private readonly StackPanel _panel = new() { Spacing = 8.0, Margin = new(4.0) };

    #endregion

    #region "Constructor"

    /// <summary>
    ///     Builds the button and its flyout.
    /// </summary>
    public ColumnFilter()
    {
        var flyout = new Flyout { Content = _panel, Placement = PlacementMode.BottomEdgeAlignedLeft };
        flyout.Opening += (_, _) => Open();
        _button.Flyout = flyout;
        Content = _button;
    }

    #endregion

    #region "Events"

    /// <summary>
    ///     Raised after every change of the rule, so the caller applies the set again.
    /// </summary>
    public event EventHandler? Changed;

    #endregion

    #region "Properties"

    /// <summary>
    ///     Runs after every change of the rule.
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
    ///     The column.
    /// </summary>
    public IFilterProperty? Property
    {
        get => GetValue(PropertyProperty);
        set => SetValue(PropertyProperty, value);
    }

    /// <summary>
    ///     Whether the column filters anything yet; an operator without its value does not.
    /// </summary>
    public bool IsActive
        => Property is { } property && Rule() is { } rule && rule.IsComplete(property.Kind);

    #endregion

    #region "Methods"

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == PropertyProperty)
        {
            ToolTip.SetTip(_button, Property is null
                ? null
                : string.Format(CultureInfo.CurrentCulture, FilterResources.FilterColumn, Property.Title));
        }
    }

    private void OnChanged()
    {
        _button.Classes.Set("accent", IsActive);
        Changed?.Invoke(this, EventArgs.Empty);

        if (ChangedCommand is { } command && command.CanExecute(null))
        {
            command.Execute(null);
        }
    }

    /// <summary>
    ///     Opening a column without a rule starts one, as the data filter does, so the operator it shows is the one it
    ///     will use.
    /// </summary>
    private void Open()
    {
        if (Property is not { } property)
        {
            return;
        }

        if (Rule() is null)
        {
            FilterSet.Rules.Add(new() { Property = property.Name, Operator = FilterOperators.For(property.Kind)[0] });
        }

        Rebuild();
    }

    private void Rebuild()
    {
        _panel.Children.Clear();

        if (Property is not { } property || Rule() is not { } rule)
        {
            return;
        }

        _panel.Children.Add(FilterEditors.Operator(property.Kind, rule, () =>
        {
            OnChanged();
            Rebuild();
        }));

        if (FilterEditors.Value(property.Kind, rule, OnChanged) is { } value)
        {
            _panel.Children.Add(value);
        }

        var clear = new Button { Content = FilterResources.Clear, HorizontalAlignment = HorizontalAlignment.Right };
        clear.Click += (_, _) =>
        {
            FilterSet.Rules.RemoveAll(entry => entry.Property == property.Name);
            OnChanged();
            _button.Flyout?.Hide();
        };
        _panel.Children.Add(clear);
    }

    private FilterRule? Rule()
        => Property is { } property
            ? FilterSet.Rules.Find(rule => rule.Property == property.Name)
            : null;

    #endregion
}
