#region "Header"

// File: FormFieldDefinition.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Avalonia.Forms.Builder;

/// <summary>
///     One field of a generated form: which value of a JSON object it edits and how.
/// </summary>
/// <param name="Key">The value's name in the JSON object.</param>
/// <param name="Label">The field's label.</param>
/// <param name="Kind">What it edits.</param>
/// <param name="Scale">
///     How many stored units one shown unit is, such as 1024 for bytes shown as KiB; the stored number is divided by it
///     for the field and multiplied again for saving.
/// </param>
/// <param name="Choices">The values of a choice.</param>
/// <param name="NumericChoice">Whether a choice is stored as a number rather than as text.</param>
/// <param name="Minimum">The smallest number, in the shown unit; none when null.</param>
/// <param name="Maximum">The largest number, in the shown unit; none when null.</param>
/// <param name="Hint">A line of help under the field.</param>
public sealed record FormFieldDefinition(
    string Key,
    string Label,
    FormFieldKind Kind,
    long Scale = 1L,
    IReadOnlyList<FormChoice>? Choices = null,
    bool NumericChoice = false,
    decimal? Minimum = null,
    decimal? Maximum = null,
    string? Hint = null);
