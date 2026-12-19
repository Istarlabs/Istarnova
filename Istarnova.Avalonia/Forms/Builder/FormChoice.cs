#region "Header"

// File: FormChoice.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Avalonia.Forms.Builder;

/// <summary>
///     One value of a <see cref="FormFieldKind.Choice" /> field.
/// </summary>
/// <param name="Value">The value as stored, written as text; a number for a numeric choice.</param>
/// <param name="Label">What the user sees.</param>
public sealed record FormChoice(string Value, string Label);
