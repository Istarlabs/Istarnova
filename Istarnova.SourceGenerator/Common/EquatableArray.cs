#region "Header"

// File: EquatableArray.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections;
using System.Collections.Immutable;

#endregion

namespace Istarnova.SourceGenerator.Common;

/// <summary>
///     An array that equals another one with the same items. An <see cref="ImmutableArray{T}" /> only equals itself, so a model that
///     holds one never equals the model of the run before, and the generator writes its output again after every key stroke.
/// </summary>
internal readonly struct EquatableArray<T>(ImmutableArray<T> items) : IEquatable<EquatableArray<T>>, IEnumerable<T> where T : IEquatable<T>
{
    #region "Properties"

    public bool IsEmpty
        => items.IsDefaultOrEmpty;

    public int Length
        => items.IsDefault ? 0 : items.Length;

    private ImmutableArray<T> Items
        => items.IsDefault ? [] : items;

    #endregion

    #region "Methods"

    public static implicit operator EquatableArray<T>(ImmutableArray<T> items)
        => new(items);

    public static implicit operator ImmutableArray<T>(EquatableArray<T> array)
        => array.Items;

    public bool Equals(EquatableArray<T> other)
        => items.AsSpan().SequenceEqual(other.Items.AsSpan());

    public override bool Equals(object? obj)
        => obj is EquatableArray<T> other && Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach (var item in Items)
        {
            hash.Add(item);
        }

        return hash.ToHashCode();
    }

    public IEnumerator<T> GetEnumerator()
        => ((IEnumerable<T>)Items).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => GetEnumerator();

    #endregion
}
