#region "Header"

// File: NaturalSortComparer.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using Avalonia.Controls;
using Istarnova.Generics.Comparer;

#endregion

namespace Istarnova.Avalonia.Grids;

/// <summary>
///     Sorts a column in natural order ("Episode 2" before "Episode 10") by the value its
///     <see cref="DataGridColumn.SortMemberPath" /> names, read as text. The path is read at every comparison, so it may be
///     set after the column switched natural order on.
/// </summary>
/// <param name="column">The column.</param>
internal sealed class NaturalSortComparer(DataGridColumn column) : IComparer
{
    #region "Fields"

    private static readonly ConcurrentDictionary<(Type Type, string Path), PropertyInfo[]> Paths = new();

    #endregion

    #region "Methods"

    /// <inheritdoc />
    public int Compare(object? x, object? y)
        => AlphanumComparator.Instance.Compare(Read(x), Read(y));

    private string? Read(object? item)
    {
        if (item is null || column.SortMemberPath is not { Length: > 0 } path)
        {
            return item?.ToString();
        }

        object? value = item;

        foreach (var property in Paths.GetOrAdd((item.GetType(), path), Resolve))
        {
            value = value is null
                ? null
                : property.GetValue(value);
        }

        return value switch
        {
            null => null,
            string text => text,
            IFormattable formattable => formattable.ToString(null, CultureInfo.CurrentCulture),
            _ => value.ToString()
        };
    }

    private static PropertyInfo[] Resolve((Type Type, string Path) key)
    {
        var properties = new List<PropertyInfo>();
        var type = key.Type;

        foreach (var name in key.Path.Split('.'))
        {
            if (type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance) is not { } property)
            {
                return [];
            }

            properties.Add(property);
            type = property.PropertyType;
        }

        return [.. properties];
    }

    #endregion
}
