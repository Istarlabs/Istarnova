#region "Header"

// File: FormFieldBase.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

#endregion

namespace Istarnova.Avalonia.Forms;

/// <summary>
///     A labelled field of a form, with FluentUI's <c>FormFieldBase</c> members: the label in a first column shared by
///     every field of the form, the editor beside it, a hint under it. <see cref="Full" /> puts the label above and lets
///     the editor take the whole width.
/// </summary>
public abstract class FormFieldBase : Grid
{
    #region "Constants"

    /// <summary>
    ///     The shared size group of the label column; a <see cref="Dialogs.FormDialogBody" /> is its scope.
    /// </summary>
    public const string LabelColumnGroup = "IstarnovaFormLabel";

    #endregion

    #region "Fields"

    /// <summary>
    ///     Whether the field puts its editor in focus when it shows.
    /// </summary>
    public static readonly StyledProperty<bool> AutofocusProperty =
        AvaloniaProperty.Register<FormFieldBase, bool>(nameof(Autofocus));

    /// <summary>
    ///     Whether the field cannot be used.
    /// </summary>
    public static readonly StyledProperty<bool> DisabledProperty =
        AvaloniaProperty.Register<FormFieldBase, bool>(nameof(Disabled));

    /// <summary>
    ///     Whether the editor takes the whole width, with the label above it.
    /// </summary>
    public static readonly StyledProperty<bool> FullProperty =
        AvaloniaProperty.Register<FormFieldBase, bool>(nameof(Full));

    /// <summary>
    ///     A line of help under the editor.
    /// </summary>
    public static readonly StyledProperty<string?> HintProperty =
        AvaloniaProperty.Register<FormFieldBase, string?>(nameof(Hint));

    /// <summary>
    ///     The label.
    /// </summary>
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<FormFieldBase, string?>(nameof(Label));

    /// <summary>
    ///     Whether the value can be seen but not changed.
    /// </summary>
    public static readonly StyledProperty<bool> ReadOnlyProperty =
        AvaloniaProperty.Register<FormFieldBase, bool>(nameof(ReadOnly));

    /// <summary>
    ///     Whether the field must be filled in; the label says so with an asterisk.
    /// </summary>
    public static readonly StyledProperty<bool> RequiredProperty =
        AvaloniaProperty.Register<FormFieldBase, bool>(nameof(Required));

    private readonly TextBlock _hint = new()
    {
        Classes = { "form-hint" },
        TextWrapping = TextWrapping.Wrap,
        Opacity = 0.7,
        FontSize = 12.0,
        Margin = new(0.0, 2.0, 0.0, 0.0)
    };

    private readonly TextBlock _label = new()
    {
        Classes = { "form-label" },
        TextWrapping = TextWrapping.Wrap,
        VerticalAlignment = VerticalAlignment.Center,
        Margin = new(0.0, 0.0, 12.0, 0.0)
    };

    private Control? _editor;

    #endregion

    #region "Constructor"

    /// <summary>
    ///     Builds the field: label, editor, hint.
    /// </summary>
    protected FormFieldBase()
    {
        ColumnDefinitions.Add(new(GridLength.Auto) { SharedSizeGroup = LabelColumnGroup, MinWidth = 160.0 });
        ColumnDefinitions.Add(new(GridLength.Star));
        RowDefinitions.Add(new(GridLength.Auto));
        RowDefinitions.Add(new(GridLength.Auto));
        RowDefinitions.Add(new(GridLength.Auto));
        Margin = new(0.0, 0.0, 0.0, 10.0);

        Children.Add(_label);
        Children.Add(_hint);

        _editor = CreateEditor();

        if (_editor is not null)
        {
            Children.Add(_editor);
        }

        Children.CollectionChanged += (_, _) => Arrange();
        UpdateLabel();
        UpdateHint();
        Arrange();
    }

    #endregion

    #region "Properties"

    /// <summary>
    ///     Whether the field puts its editor in focus when it shows.
    /// </summary>
    public bool Autofocus
    {
        get => GetValue(AutofocusProperty);
        set => SetValue(AutofocusProperty, value);
    }

    /// <summary>
    ///     Whether the field cannot be used.
    /// </summary>
    public bool Disabled
    {
        get => GetValue(DisabledProperty);
        set => SetValue(DisabledProperty, value);
    }

    /// <summary>
    ///     Whether the editor takes the whole width, with the label above it.
    /// </summary>
    public bool Full
    {
        get => GetValue(FullProperty);
        set => SetValue(FullProperty, value);
    }

    /// <summary>
    ///     A line of help under the editor.
    /// </summary>
    public string? Hint
    {
        get => GetValue(HintProperty);
        set => SetValue(HintProperty, value);
    }

    /// <summary>
    ///     The label.
    /// </summary>
    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>
    ///     Whether the value can be seen but not changed.
    /// </summary>
    public bool ReadOnly
    {
        get => GetValue(ReadOnlyProperty);
        set => SetValue(ReadOnlyProperty, value);
    }

    /// <summary>
    ///     Whether the field must be filled in.
    /// </summary>
    public bool Required
    {
        get => GetValue(RequiredProperty);
        set => SetValue(RequiredProperty, value);
    }

    /// <summary>
    ///     The editor: the one the field made, else the first control placed in it.
    /// </summary>
    protected Control? Editor
        => _editor ?? Children.FirstOrDefault(child => child != _label && child != _hint);

    /// <summary>
    ///     Whether the editor shows the label itself, as a check box does beside its box.
    /// </summary>
    protected virtual bool LabelInEditor => false;

    #endregion

    #region "Methods"

    /// <summary>
    ///     Makes the editor and binds it to the value; null for a field whose editor is placed in it.
    /// </summary>
    protected abstract Control? CreateEditor();

    /// <summary>
    ///     Shows the value as read-only; by default the editor is disabled.
    /// </summary>
    protected virtual void ApplyReadOnly(Control editor, bool readOnly)
        => editor.IsEnabled = !readOnly;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (Autofocus)
        {
            Editor?.Focus();
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == LabelProperty || change.Property == RequiredProperty)
        {
            UpdateLabel();
        }
        else if (change.Property == HintProperty)
        {
            UpdateHint();
        }
        else if (change.Property == FullProperty)
        {
            Arrange();
        }
        else if (change.Property == DisabledProperty)
        {
            IsEnabled = !Disabled;
        }
        else if (change.Property == ReadOnlyProperty && Editor is { } editor)
        {
            ApplyReadOnly(editor, ReadOnly);
        }
    }

    private void Arrange()
    {
        var full = Full;

        SetRow(_label, 0);
        SetColumn(_label, 0);
        SetColumnSpan(_label, full ? 2 : 1);
        _label.Margin = full
            ? new(0.0, 0.0, 0.0, 4.0)
            : new(0.0, 0.0, 12.0, 0.0);

        foreach (var child in Children.Where(child => child != _label && child != _hint))
        {
            SetRow(child, full ? 1 : 0);
            SetColumn(child, full || LabelInEditor ? 0 : 1);
            SetColumnSpan(child, full || LabelInEditor ? 2 : 1);
        }

        SetRow(_hint, full ? 2 : 1);
        SetColumn(_hint, full ? 0 : 1);
        SetColumnSpan(_hint, full ? 2 : 1);
    }

    private void UpdateHint()
    {
        _hint.Text = Hint;
        _hint.IsVisible = !string.IsNullOrEmpty(Hint);
    }

    private void UpdateLabel()
    {
        _label.Text = Required
            ? $"{Label} *"
            : Label;
        _label.IsVisible = !LabelInEditor && !string.IsNullOrEmpty(Label);
    }

    #endregion
}
