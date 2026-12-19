#region "Header"

// File: FilterEditorsTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Avalonia.Threading;
using Istarnova.Avalonia.Filtering;
using Istarnova.Filtering;

#endregion

namespace Istarnova.Tests.Avalonia.Filtering;

public sealed class FilterEditorsTests
{
    [Fact]
    public Task Value_ShouldEditTheRule_AndBeAbsentWhereTheOperatorNeedsNone()
        => HeadlessSession.RunAsync(() =>
        {
            var changes = 0;
            var rule = new FilterRule { Property = "name", Operator = FilterOperator.Contains };

            var text = FilterEditors.Value(FilterKind.Text, rule, () => changes++).Should().BeOfType<TextBox>().Subject;
            text.Text = "ueki";
            Dispatcher.UIThread.RunJobs();

            rule.Text.Should().Be("ueki");
            changes.Should().Be(1);

            rule.Operator = FilterOperator.IsEmpty;
            FilterEditors.Value(FilterKind.Text, rule, () => changes++).Should().BeNull();
            FilterEditors.Value(FilterKind.Boolean, new() { Operator = FilterOperator.IsTrue }, () => { }).Should().BeNull();
        });

    [Fact]
    public Task Operator_ShouldOfferTheKindsOperators_AndSetTheChosenOne()
        => HeadlessSession.RunAsync(() =>
        {
            var rule = new FilterRule { Operator = FilterOperators.For(FilterKind.Number)[0] };
            var editor = FilterEditors.Operator(FilterKind.Number, rule, () => { });

            editor.ItemCount.Should().Be(FilterOperators.For(FilterKind.Number).Count);
            editor.SelectedItem = FilterOperator.GreaterThan;

            rule.Operator.Should().Be(FilterOperator.GreaterThan);
        });
}
