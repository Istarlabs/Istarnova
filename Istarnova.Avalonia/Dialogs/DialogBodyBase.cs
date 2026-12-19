#region "Header"

// File: DialogBodyBase.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;

#endregion

namespace Istarnova.Avalonia.Dialogs;

/// <summary>
///     What the dialog bodies share: a title with an icon, the content (scrolling when it is taller than the window, and
///     the scope the form fields line up their labels in), and a footer the body supplies.
/// </summary>
public abstract class DialogBodyBase : ContentControl
{
    #region "Fields"

    /// <summary>
    ///     What stands before the title: a <c>PathIcon</c>, an image, a glyph.
    /// </summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<DialogBodyBase, object?>(nameof(Icon));

    /// <summary>
    ///     The heading over the content; none when empty.
    /// </summary>
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<DialogBodyBase, string?>(nameof(Title));

    private StackPanel? _header;

    #endregion

    #region "Constructor"

    /// <summary>
    ///     Builds the body.
    /// </summary>
    protected DialogBodyBase()
        => Template = new FuncControlTemplate<DialogBodyBase>((owner, _) => owner.Build());

    #endregion

    #region "Properties"

    /// <summary>
    ///     What stands before the title.
    /// </summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    ///     The heading over the content.
    /// </summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    #endregion

    #region "Methods"

    /// <summary>
    ///     The footer: buttons, error line, busy indicator.
    /// </summary>
    protected abstract Control CreateFooter();

    /// <summary>
    ///     The dialog the body sits in.
    /// </summary>
    protected IDialogInstance? Dialog()
        => DialogWindow.Of(this);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TitleProperty && _header is not null)
        {
            _header.IsVisible = !string.IsNullOrEmpty(Title);
        }
    }

    private DockPanel Build()
    {
        var icon = new ContentPresenter { VerticalAlignment = VerticalAlignment.Center };
        icon[!ContentPresenter.ContentProperty] = this[!IconProperty];

        var title = new TextBlock
        {
            FontSize = 20.0,
            FontWeight = FontWeight.SemiBold,
            TextWrapping = TextWrapping.Wrap,
            VerticalAlignment = VerticalAlignment.Center
        };
        title[!TextBlock.TextProperty] = this[!TitleProperty];

        var header = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 10.0,
            Margin = new(0.0, 0.0, 0.0, 16.0),
            Children = { icon, title }
        };
        header.IsVisible = !string.IsNullOrEmpty(Title);
        _header = header;

        var content = new ContentPresenter { Name = "PART_ContentPresenter" };
        content[!ContentPresenter.ContentProperty] = this[!ContentProperty];
        content[!ContentPresenter.ContentTemplateProperty] = this[!ContentTemplateProperty];
        Grid.SetIsSharedSizeScope(content, true);

        var footer = CreateFooter();
        DockPanel.SetDock(header, Dock.Top);
        DockPanel.SetDock(footer, Dock.Bottom);

        return new()
        {
            Margin = new(20.0),
            Children =
            {
                header,
                footer,
                new ScrollViewer { Content = content, Padding = new(0.0, 0.0, 12.0, 0.0) }
            }
        };
    }

    #endregion
}
