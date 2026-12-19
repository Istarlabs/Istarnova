#region "Header"

// File: FormNumberField.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

#endregion

namespace Istarnova.Avalonia.Forms;

/// <summary>
///     A number between <see cref="Minimum" /> and <see cref="Maximum" />.
/// </summary>
public sealed class FormNumberField : FormFieldBase<decimal?>
{
    #region "Fields"

    /// <summary>
    ///     How the number is written, such as <c>0.##</c>; plain when empty.
    /// </summary>
    public static readonly StyledProperty<string> FormatStringProperty =
        AvaloniaProperty.Register<FormNumberField, string>(nameof(FormatString), string.Empty);

    /// <summary>
    ///     How much the arrows change the number.
    /// </summary>
    public static readonly StyledProperty<decimal> IncrementProperty =
        AvaloniaProperty.Register<FormNumberField, decimal>(nameof(Increment), 1m);

    /// <summary>
    ///     The largest number.
    /// </summary>
    public static readonly StyledProperty<decimal> MaximumProperty =
        AvaloniaProperty.Register<FormNumberField, decimal>(nameof(Maximum), decimal.MaxValue);

    /// <summary>
    ///     The smallest number.
    /// </summary>
    public static readonly StyledProperty<decimal> MinimumProperty =
        AvaloniaProperty.Register<FormNumberField, decimal>(nameof(Minimum), decimal.MinValue);

    private NumericUpDown _editor = null!;

    #endregion

    #region "Properties"

    /// <summary>
    ///     How the number is written, such as <c>0.##</c>.
    /// </summary>
    public string FormatString
    {
        get => GetValue(FormatStringProperty);
        set => SetValue(FormatStringProperty, value);
    }

    /// <summary>
    ///     How much the arrows change the number.
    /// </summary>
    public decimal Increment
    {
        get => GetValue(IncrementProperty);
        set => SetValue(IncrementProperty, value);
    }

    /// <summary>
    ///     The largest number.
    /// </summary>
    public decimal Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    /// <summary>
    ///     The smallest number.
    /// </summary>
    public decimal Minimum
    {
        get => GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    #endregion

    #region "Methods"

    /// <inheritdoc />
    protected override Control CreateEditor()
    {
        _editor = new() { HorizontalAlignment = HorizontalAlignment.Stretch };
        BindValue(_editor, NumericUpDown.ValueProperty);
        _editor[!NumericUpDown.MinimumProperty] = this[!MinimumProperty];
        _editor[!NumericUpDown.MaximumProperty] = this[!MaximumProperty];
        _editor[!NumericUpDown.IncrementProperty] = this[!IncrementProperty];
        _editor[!NumericUpDown.FormatStringProperty] = this[!FormatStringProperty];

        return _editor;
    }

    /// <inheritdoc />
    protected override void ApplyReadOnly(Control editor, bool readOnly)
        => _editor.IsReadOnly = readOnly;

    #endregion
}
