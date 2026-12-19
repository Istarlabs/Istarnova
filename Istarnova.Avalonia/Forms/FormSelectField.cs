#region "Header"

// File: FormSelectField.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Layout;

#endregion

namespace Istarnova.Avalonia.Forms;

/// <summary>
///     One of a list. <see cref="FormFieldBase{TValue}.Value" /> is the chosen item, or what
///     <see cref="SelectedValueBinding" /> reads from it; <see cref="DisplayMemberBinding" /> says what the list shows. For
///     an enum's display list: <c>DisplayMemberBinding="{Binding Value}" SelectedValueBinding="{Binding Key}"</c>.
/// </summary>
public sealed class FormSelectField : FormFieldBase<object>
{
    #region "Fields"

    /// <summary>
    ///     What the list shows of an item.
    /// </summary>
    public static readonly StyledProperty<BindingBase?> DisplayMemberBindingProperty =
        AvaloniaProperty.Register<FormSelectField, BindingBase?>(nameof(DisplayMemberBinding));

    /// <summary>
    ///     The items to choose from.
    /// </summary>
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<FormSelectField, IEnumerable?>(nameof(ItemsSource));

    /// <summary>
    ///     What the value is of a chosen item; the item itself when not set.
    /// </summary>
    public static readonly StyledProperty<BindingBase?> SelectedValueBindingProperty =
        AvaloniaProperty.Register<FormSelectField, BindingBase?>(nameof(SelectedValueBinding));

    private ComboBox _editor = null!;

    #endregion

    #region "Properties"

    /// <summary>
    ///     What the list shows of an item.
    /// </summary>
    [AssignBinding]
    public BindingBase? DisplayMemberBinding
    {
        get => GetValue(DisplayMemberBindingProperty);
        set => SetValue(DisplayMemberBindingProperty, value);
    }

    /// <summary>
    ///     The items to choose from.
    /// </summary>
    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>
    ///     What the value is of a chosen item; the item itself when not set.
    /// </summary>
    [AssignBinding]
    public BindingBase? SelectedValueBinding
    {
        get => GetValue(SelectedValueBindingProperty);
        set => SetValue(SelectedValueBindingProperty, value);
    }

    #endregion

    #region "Methods"

    /// <inheritdoc />
    protected override Control CreateEditor()
    {
        _editor = new() { HorizontalAlignment = HorizontalAlignment.Stretch };
        _editor[!ItemsControl.ItemsSourceProperty] = this[!ItemsSourceProperty];
        BindValue(_editor, SelectingItemsControl.SelectedValueProperty);

        return _editor;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == DisplayMemberBindingProperty)
        {
            _editor.DisplayMemberBinding = DisplayMemberBinding;
        }
        else if (change.Property == SelectedValueBindingProperty)
        {
            _editor.SelectedValueBinding = SelectedValueBinding;
        }
    }

    #endregion
}
