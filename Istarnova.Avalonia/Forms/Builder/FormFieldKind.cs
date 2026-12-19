#region "Header"

// File: FormFieldKind.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using NetEscapades.EnumGenerators;

#endregion

namespace Istarnova.Avalonia.Forms.Builder;

/// <summary>
///     What a generated field edits, and so which form field shows it.
/// </summary>
[EnumExtensions]
public enum FormFieldKind
{
    /// <summary>
    ///     A yes or no: <see cref="FormCheckboxField" />.
    /// </summary>
    Toggle = 0,

    /// <summary>
    ///     A whole number, sent as one: <see cref="FormNumberField" />.
    /// </summary>
    Number = 1,

    /// <summary>
    ///     A number with two decimals: <see cref="FormNumberField" />.
    /// </summary>
    Decimal = 2,

    /// <summary>
    ///     A line of text: <see cref="FormTextField" />.
    /// </summary>
    Text = 3,

    /// <summary>
    ///     A text of several lines: <see cref="FormTextAreaField" />.
    /// </summary>
    MultilineText = 4,

    /// <summary>
    ///     A secret that is never loaded; an empty field keeps the stored one.
    /// </summary>
    Password = 5,

    /// <summary>
    ///     One of <see cref="FormFieldDefinition.Choices" />: <see cref="FormSelectField" />.
    /// </summary>
    Choice = 6
}
