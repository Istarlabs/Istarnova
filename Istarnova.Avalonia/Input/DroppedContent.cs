#region "Header"

// File: DroppedContent.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Avalonia.Input;

/// <summary>
///     What was dropped: files from a file manager by their local paths, and text from a browser or editor by its lines.
/// </summary>
/// <param name="Paths">The local paths of the dropped files.</param>
/// <param name="Lines">The non-empty lines of dropped text, trimmed.</param>
public sealed record DroppedContent(IReadOnlyList<string> Paths, IReadOnlyList<string> Lines)
{
    #region "Properties"

    /// <summary>
    ///     Whether the drop carried neither files nor text.
    /// </summary>
    public bool IsEmpty
        => Paths.Count == 0 && Lines.Count == 0;

    #endregion
}
