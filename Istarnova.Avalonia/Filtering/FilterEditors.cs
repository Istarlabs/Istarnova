#region "Header"

// File: FilterEditors.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Istarnova.Filtering;

#endregion

namespace Istarnova.Avalonia.Filtering;

/// <summary>
///     The editors of one <see cref="FilterRule" />: its operator and, where the operator needs one, its value. Each edit
///     changes the rule and reports it.
/// </summary>
internal static class FilterEditors
{
    #region "Methods"

    /// <summary>
    ///     A list of the operators the property's kind allows.
    /// </summary>
    public static ComboBox Operator(FilterKind kind, FilterRule rule, Action changed)
    {
        var editor = new ComboBox
        {
            MinWidth = 150.0,
            ItemsSource = FilterOperators.For(kind),
            SelectedItem = rule.Operator,
            ItemTemplate = new FuncDataTemplate<FilterOperator>((filterOperator, _) =>
                new TextBlock { Text = FilterOperatorExtensions.GetDisplayName(filterOperator) })
        };
        editor.SelectionChanged += (_, _) =>
        {
            if (editor.SelectedItem is FilterOperator filterOperator && filterOperator != rule.Operator)
            {
                rule.Operator = filterOperator;
                changed();
            }
        };

        return editor;
    }

    /// <summary>
    ///     The value's editor for the property's kind; null where the operator needs none.
    /// </summary>
    public static Control? Value(FilterKind kind, FilterRule rule, Action changed)
    {
        if (!FilterOperators.NeedsValue(rule.Operator))
        {
            return null;
        }

        switch (kind)
        {
            case FilterKind.Number:
                var number = new NumericUpDown { MinWidth = 140.0, Value = rule.Number };
                number.ValueChanged += (_, args) =>
                {
                    rule.Number = args.NewValue;
                    changed();
                };

                return number;
            case FilterKind.Date:
                var date = new CalendarDatePicker { SelectedDate = rule.Date?.ToDateTime(TimeOnly.MinValue) };
                date.SelectedDateChanged += (_, _) =>
                {
                    rule.Date = date.SelectedDate is { } picked ? DateOnly.FromDateTime(picked) : null;
                    changed();
                };

                return date;
            case FilterKind.Boolean:
                return null;
            default:
                var text = new TextBox { MinWidth = 160.0, Text = rule.Text };
                text.TextChanged += (_, _) =>
                {
                    rule.Text = text.Text;
                    changed();
                };

                return text;
        }
    }

    #endregion
}
