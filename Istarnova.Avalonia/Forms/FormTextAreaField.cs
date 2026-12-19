#region "Header"

// File: FormTextAreaField.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

#endregion

namespace Istarnova.Avalonia.Forms;

/// <summary>
///     A text of several lines; Enter starts a new line.
/// </summary>
public sealed class FormTextAreaField : FormTextField
{
    #region "Constants"

    private const int DefaultRows = 5;

    private const double LineHeight = 20.0;

    #endregion

    #region "Fields"

    /// <summary>
    ///     How many lines the editor shows at least.
    /// </summary>
    public static readonly StyledProperty<int> RowsProperty =
        AvaloniaProperty.Register<FormTextAreaField, int>(nameof(Rows), DefaultRows);

    #endregion

    #region "Properties"

    /// <summary>
    ///     How many lines the editor shows at least.
    /// </summary>
    public int Rows
    {
        get => GetValue(RowsProperty);
        set => SetValue(RowsProperty, value);
    }

    #endregion

    #region "Methods"

    /// <inheritdoc />
    protected override Control CreateEditor()
    {
        var editor = (TextBox)base.CreateEditor();
        editor.AcceptsReturn = true;
        editor.TextWrapping = TextWrapping.Wrap;
        editor.MinHeight = DefaultRows * LineHeight;

        return editor;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == RowsProperty)
        {
            TextBox.MinHeight = Rows * LineHeight;
        }
    }

    #endregion
}
