#region "Header"

// File: FormBuilderView.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Media;

#endregion

namespace Istarnova.Avalonia.Forms.Builder;

/// <summary>
///     Shows generated sections as tabs, each with its fields made of the same <c>Form…Field</c>s a hand-written dialog
///     uses, so a generated form looks like one.
/// </summary>
public sealed class FormBuilderView : UserControl
{
    #region "Fields"

    /// <summary>
    ///     The sections to show, from <see cref="FormSection.Build" />.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<FormSection>?> SectionsProperty =
        AvaloniaProperty.Register<FormBuilderView, IReadOnlyList<FormSection>?>(nameof(Sections));

    private readonly TabControl _tabs = new()
    {
        TabStripPlacement = Dock.Left,
        ItemTemplate = new FuncDataTemplate<FormSection>((section, _) => new TextBlock { Text = section?.Title }),
        ContentTemplate = new FuncDataTemplate<FormSection>((section, _) => CreateSection(section))
    };

    #endregion

    #region "Constructor"

    /// <summary>
    ///     Builds the view.
    /// </summary>
    public FormBuilderView()
        => Content = _tabs;

    #endregion

    #region "Properties"

    /// <summary>
    ///     The sections to show.
    /// </summary>
    public IReadOnlyList<FormSection>? Sections
    {
        get => GetValue(SectionsProperty);
        set => SetValue(SectionsProperty, value);
    }

    #endregion

    #region "Methods"

    /// <summary>
    ///     The form field for one generated field, bound to it.
    /// </summary>
    internal static FormFieldBase CreateField(FormFieldValue value)
    {
        var definition = value.Definition;
        FormFieldBase field = definition.Kind switch
        {
            FormFieldKind.Toggle => Bound(new FormCheckboxField(), FormCheckboxField.ValueProperty,
                nameof(FormFieldValue.Toggle)),
            FormFieldKind.Number or FormFieldKind.Decimal => Bound(new FormNumberField
            {
                Minimum = definition.Minimum ?? decimal.MinValue,
                Maximum = definition.Maximum ?? decimal.MaxValue,
                FormatString = definition.Kind == FormFieldKind.Decimal ? "0.00" : "0",
                Increment = definition.Kind == FormFieldKind.Decimal ? 0.1m : 1m
            }, FormNumberField.ValueProperty, nameof(FormFieldValue.Number)),
            FormFieldKind.MultilineText => Bound(new FormTextAreaField(), FormTextField.ValueProperty,
                nameof(FormFieldValue.Text)),
            FormFieldKind.Password => Bound(new FormTextField
            {
                Password = true,
                Placeholder = ComponentResources.FormPasswordKeepHint
            }, FormTextField.ValueProperty, nameof(FormFieldValue.Text)),
            FormFieldKind.Choice => Bound(new FormSelectField
            {
                ItemsSource = definition.Choices ?? [],
                DisplayMemberBinding = new ReflectionBinding(nameof(FormChoice.Label))
            }, FormSelectField.ValueProperty, nameof(FormFieldValue.Choice)),
            _ => Bound(new FormTextField(), FormTextField.ValueProperty, nameof(FormFieldValue.Text))
        };

        field.Label = definition.Label;
        field.Hint = definition.Hint;
        field.DataContext = value;

        return field;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SectionsProperty)
        {
            _tabs.ItemsSource = Sections;
            _tabs.SelectedIndex = Sections is { Count: > 0 } ? 0 : -1;
        }
    }

    private static FormFieldBase Bound(FormFieldBase field, AvaloniaProperty property, string path)
    {
        field.Bind(property, new ReflectionBinding(path) { Mode = BindingMode.TwoWay });

        return field;
    }

    private static ScrollViewer CreateSection(FormSection? section)
    {
        var fields = new StackPanel { Margin = new(12.0, 0.0, 12.0, 12.0) };
        Grid.SetIsSharedSizeScope(fields, true);

        if (section is null)
        {
            return new() { Content = fields };
        }

        if (!string.IsNullOrEmpty(section.Hint))
        {
            fields.Children.Add(new TextBlock
            {
                Text = section.Hint,
                Opacity = 0.7,
                TextWrapping = TextWrapping.Wrap,
                Margin = new(0.0, 0.0, 0.0, 12.0)
            });
        }

        foreach (var value in section.Fields)
        {
            fields.Children.Add(CreateField(value));
        }

        return new() { Content = fields };
    }

    #endregion
}
