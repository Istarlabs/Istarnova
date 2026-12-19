#region "Header"

// File: FormCheckboxField.cs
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
///     A yes or no, as a check box with the label beside it.
/// </summary>
public sealed class FormCheckboxField : FormFieldBase<bool>
{
    #region "Properties"

    /// <inheritdoc />
    protected override bool LabelInEditor => true;

    #endregion

    #region "Methods"

    /// <inheritdoc />
    protected override Control CreateEditor()
    {
        var editor = new CheckBox();
        BindValue(editor, CheckBox.IsCheckedProperty);
        editor[!ContentControl.ContentProperty] = this[!LabelProperty];

        return editor;
    }

    #endregion
}
