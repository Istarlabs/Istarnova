#region "Header"

// File: FormSwitchField.cs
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
///     An on or off, as a toggle switch beside the label.
/// </summary>
public sealed class FormSwitchField : FormFieldBase<bool>
{
    #region "Methods"

    /// <inheritdoc />
    protected override Control CreateEditor()
    {
        var editor = new ToggleSwitch();
        BindValue(editor, ToggleSwitch.IsCheckedProperty);

        return editor;
    }

    #endregion
}
