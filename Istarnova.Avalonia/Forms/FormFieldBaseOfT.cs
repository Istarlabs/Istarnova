#region "Header"

// File: FormFieldBaseOfT.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;

#endregion

namespace Istarnova.Avalonia.Forms;

/// <summary>
///     A field with a typed <see cref="Value" />, as FluentUI's <c>FormFieldBase&lt;TValue&gt;</c>.
/// </summary>
/// <typeparam name="TValue">What the editor edits.</typeparam>
public abstract class FormFieldBase<TValue> : FormFieldBase
{
    #region "Fields"

    /// <summary>
    ///     The value, bound both ways by default; a validation error of the bound property shows on the editor.
    /// </summary>
    // XAML never names this class, only the fields deriving from it, which are not generic.
#pragma warning disable AVP1002
    public static readonly StyledProperty<TValue?> ValueProperty =
        AvaloniaProperty.Register<FormFieldBase<TValue>, TValue?>(
            nameof(Value),
            defaultBindingMode: BindingMode.TwoWay,
            enableDataValidation: true);
#pragma warning restore AVP1002

    #endregion

    #region "Properties"

    /// <summary>
    ///     The value.
    /// </summary>
    public TValue? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    #endregion

    #region "Methods"

    /// <summary>
    ///     Binds a property of the editor both ways to <see cref="Value" />.
    /// </summary>
    protected void BindValue(Control editor, AvaloniaProperty editorProperty)
        => editor[!!editorProperty] = this[!!ValueProperty];

    protected override void UpdateDataValidation(AvaloniaProperty property, BindingValueType state, Exception? error)
    {
        base.UpdateDataValidation(property, state, error);

        if (property == ValueProperty && Editor is { } editor)
        {
            DataValidationErrors.SetError(editor, error);
        }
    }

    #endregion
}
