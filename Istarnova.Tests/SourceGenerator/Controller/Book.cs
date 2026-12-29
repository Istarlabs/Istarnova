#region "Header"

// File: Book.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Tests.SourceGenerator.Controller;

/// <summary>
///     An entity with a single key that is named after it, and one property of every kind the DTOs treat differently.
/// </summary>
public class Book
{
    #region "Properties"

    public static int MaxTitleLength
        => 100;

    public int BookId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Isbn { get; init; } = string.Empty;
    public string? Subtitle { get; set; }
    public string Title { get; set; } = string.Empty;

    #endregion
}
