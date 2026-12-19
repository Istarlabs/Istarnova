#region "Header"

// File: FormTextField.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;
using Avalonia.Controls;

#endregion

namespace Istarnova.Avalonia.Forms;

/// <summary>
///     A line of text, or a password with <see cref="Password" />.
/// </summary>
public class FormTextField : FormFieldBase<string>
{
    #region "Fields"

    /// <summary>
    ///     The most characters the text may have; no limit at 0.
    /// </summary>
    public static readonly StyledProperty<int> MaxLengthProperty =
        AvaloniaProperty.Register<FormTextField, int>(nameof(MaxLength));

    /// <summary>
    ///     Whether the text is a password, shown as dots.
    /// </summary>
    public static readonly StyledProperty<bool> PasswordProperty =
        AvaloniaProperty.Register<FormTextField, bool>(nameof(Password));

    /// <summary>
    ///     What the empty editor shows.
    /// </summary>
    public static readonly StyledProperty<string?> PlaceholderProperty =
        AvaloniaProperty.Register<FormTextField, string?>(nameof(Placeholder));

    #endregion

    #region "Properties"

    /// <summary>
    ///     The most characters the text may have; no limit at 0.
    /// </summary>
    public int MaxLength
    {
        get => GetValue(MaxLengthProperty);
        set => SetValue(MaxLengthProperty, value);
    }

    /// <summary>
    ///     Whether the text is a password, shown as dots.
    /// </summary>
    public bool Password
    {
        get => GetValue(PasswordProperty);
        set => SetValue(PasswordProperty, value);
    }

    /// <summary>
    ///     What the empty editor shows.
    /// </summary>
    public string? Placeholder
    {
        get => GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>
    ///     The text box, for the multi-line field to adjust.
    /// </summary>
    protected TextBox TextBox { get; private set; } = null!;

    #endregion

    #region "Methods"

    /// <inheritdoc />
    protected override Control CreateEditor()
    {
        TextBox = new();
        BindValue(TextBox, TextBox.TextProperty);
        TextBox[!TextBox.MaxLengthProperty] = this[!MaxLengthProperty];
        TextBox[!TextBox.PlaceholderTextProperty] = this[!PlaceholderProperty];

        return TextBox;
    }

    /// <inheritdoc />
    protected override void ApplyReadOnly(Control editor, bool readOnly)
        => TextBox.IsReadOnly = readOnly;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == PasswordProperty)
        {
            TextBox.PasswordChar = Password
                ? '•'
                : default;
            TextBox.RevealPassword = false;
        }
    }

    #endregion
}
