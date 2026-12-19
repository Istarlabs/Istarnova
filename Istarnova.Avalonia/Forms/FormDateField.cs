#region "Header"

// File: FormDateField.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Avalonia.Layout;

#endregion

namespace Istarnova.Avalonia.Forms;

/// <summary>
///     A date, picked from a calendar or typed in the current language's format.
/// </summary>
public sealed class FormDateField : FormFieldBase<DateTime?>
{
    #region "Methods"

    /// <inheritdoc />
    protected override Control CreateEditor()
    {
        var editor = new CalendarDatePicker { HorizontalAlignment = HorizontalAlignment.Stretch };
        BindValue(editor, CalendarDatePicker.SelectedDateProperty);

        return editor;
    }

    #endregion
}
