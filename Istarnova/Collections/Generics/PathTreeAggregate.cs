#region "Header"

// File: PathTreeAggregate.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Collections.Generics;

/// <summary>
///     What a folder of a <see cref="PathTree{TNode,TItem}" /> usually shows of its children, in one pass each without
///     LINQ: the aggregation runs for every folder on every refresh.
/// </summary>
public static class PathTreeAggregate
{
    #region "Methods"

    /// <summary>
    ///     The sum of a value, e.g. the sizes.
    /// </summary>
    public static long Sum<TNode>(IList<TNode> children, Func<TNode, long> value)
    {
        ArgumentNullException.ThrowIfNull(children);
        ArgumentNullException.ThrowIfNull(value);

        var sum = 0L;

        for (var index = 0; index < children.Count; index++)
        {
            sum += value(children[index]);
        }

        return sum;
    }

    /// <summary>
    ///     The average of a value weighted by another, e.g. the progress weighted by the size.
    /// </summary>
    /// <returns>The average; 0 when the weights add up to 0.</returns>
    public static double WeightedAverage<TNode>(IList<TNode> children, Func<TNode, double> value,
        Func<TNode, double> weight)
    {
        ArgumentNullException.ThrowIfNull(children);
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(weight);

        var weighted = 0.0;
        var total = 0.0;

        for (var index = 0; index < children.Count; index++)
        {
            var child = children[index];
            var childWeight = weight(child);
            weighted += value(child) * childWeight;
            total += childWeight;
        }

        return total == 0.0 ? 0.0 : weighted / total;
    }

    /// <summary>
    ///     The value all children share, e.g. one priority or one check state; what a three-state check box shows as
    ///     checked or unchecked, and as mixed when this returns false.
    /// </summary>
    /// <param name="children">The children.</param>
    /// <param name="value">The value of one child.</param>
    /// <param name="common">The shared value, when there is one.</param>
    /// <returns>Whether there are children and all have the same value.</returns>
    public static bool TryGetCommonValue<TNode, TValue>(IList<TNode> children, Func<TNode, TValue> value,
        out TValue? common)
    {
        ArgumentNullException.ThrowIfNull(children);
        ArgumentNullException.ThrowIfNull(value);

        common = default;

        if (children.Count == 0)
        {
            return false;
        }

        var first = value(children[0]);

        for (var index = 1; index < children.Count; index++)
        {
            if (!EqualityComparer<TValue>.Default.Equals(first, value(children[index])))
            {
                return false;
            }
        }

        common = first;

        return true;
    }

    #endregion
}
