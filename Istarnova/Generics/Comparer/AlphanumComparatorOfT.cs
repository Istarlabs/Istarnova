#region "Header"

// File: AlphanumComparatorOfT.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections;

#endregion

namespace Istarnova.Generics.Comparer;

/// <summary>
///     Orders items naturally by a text of theirs ("Episode 2" before "Episode 10"), through
///     <see cref="AlphanumComparator" />. It is also a non-generic <see cref="IComparer" />, which is what a data grid
///     column's custom sort takes: one instance per column instead of one class.
/// </summary>
/// <typeparam name="T">The item.</typeparam>
/// <param name="keySelector">The text to sort by; read twice per comparison, so keep it cheap (a property).</param>
public sealed class AlphanumComparator<T>(Func<T, string?> keySelector) : IComparer<T>, IComparer
{
    #region "Methods"

    /// <inheritdoc />
    public int Compare(T? x, T? y)
        => (x, y) switch
        {
            (null, null) => 0,
            (null, var _) => -1,
            (var _, null) => 1,
            var _ => AlphanumComparator.Instance.Compare(keySelector(x), keySelector(y)),
        };

    /// <summary>
    ///     Compares two objects as <typeparamref name="T" />; one that is not a <typeparamref name="T" /> sorts as null,
    ///     before every item.
    /// </summary>
    public int Compare(object? x, object? y)
        => Compare(x is T left ? left : default, y is T right ? right : default);

    #endregion
}
