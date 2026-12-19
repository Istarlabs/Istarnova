#region "Header"

// File: FormSectionDefinition.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Avalonia.Forms.Builder;

/// <summary>
///     A group of fields, shown as one tab of a <see cref="FormBuilderView" />.
/// </summary>
/// <param name="Title">The tab's title.</param>
/// <param name="Fields">The fields, in order.</param>
/// <param name="Hint">A line over the fields.</param>
public sealed record FormSectionDefinition(string Title, IReadOnlyList<FormFieldDefinition> Fields, string? Hint = null);
