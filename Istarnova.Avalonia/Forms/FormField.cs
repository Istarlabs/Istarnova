#region "Header"

// File: FormField.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;

#endregion

namespace Istarnova.Avalonia.Forms;

/// <summary>
///     A labelled field around any editor placed in it, for what the typed fields do not cover:
///     <c>&lt;ia:FormField Label="..."&gt;&lt;Slider .../&gt;&lt;/ia:FormField&gt;</c>.
/// </summary>
public sealed class FormField : FormFieldBase<object?>
{
    #region "Methods"

    /// <inheritdoc />
    protected override Control? CreateEditor()
        => null;

    #endregion
}
