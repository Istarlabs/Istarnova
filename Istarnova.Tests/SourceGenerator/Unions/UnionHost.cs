#region "Header"

// File: UnionHost.cs
// Created 2026/12/26
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.SourceGenerator.Attributes.Common.Unions;

#endregion

namespace Istarnova.Tests.SourceGenerator.Unions;

public static partial class UnionHost<TKey>
    where TKey : struct
{
    [TypedUnion]
    internal readonly partial struct Entry
    {
        public partial Entry(TKey key);
        public partial Entry((int Left, string Right) @event);
        public partial Entry(in Guid value);
        public partial Entry(List<string?>? names);
    }
}
