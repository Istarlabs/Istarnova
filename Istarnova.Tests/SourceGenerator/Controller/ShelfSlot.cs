#region "Header"

// File: ShelfSlot.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.SourceGenerator.Attributes.Data.Equatable;

#endregion

namespace Istarnova.Tests.SourceGenerator.Controller;

/// <summary>
///     An entity with a key of two parts, which it names for <c>[AutoEquatable]</c> already.
/// </summary>
[AutoEquatable(KeyProperties = $"{nameof(ShelfId)}, {nameof(Position)}")]
public partial class ShelfSlot
{
    #region "Properties"

    public string Label { get; set; } = string.Empty;
    public int Position { get; set; }
    public int ShelfId { get; set; }

    #endregion
}
