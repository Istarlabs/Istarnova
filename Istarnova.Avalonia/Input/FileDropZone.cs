#region "Header"

// File: FileDropZone.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;

#endregion

namespace Istarnova.Avalonia.Input;

/// <summary>
///     A framed area that takes dropped files and text, as FluentUI's <c>FileDropZone</c>: <see cref="Text" /> and
///     <see cref="Icon" /> say what to drop, <see cref="Accept" /> limits the file types, and every drop arrives as
///     <see cref="Dropped" /> and through <see cref="DroppedCommand" />. For a whole window, <see cref="Read" /> and
///     <see cref="AcceptCopy" /> do the same in its own drop handlers.
/// </summary>
public sealed class FileDropZone : UserControl
{
    #region "Fields"

    /// <summary>
    ///     The file extensions taken, separated by commas (<c>.torrent,.txt</c>); every file when empty.
    /// </summary>
    public static readonly StyledProperty<string?> AcceptProperty =
        AvaloniaProperty.Register<FileDropZone, string?>(nameof(Accept));

    /// <summary>
    ///     Whether drops are refused.
    /// </summary>
    public static readonly StyledProperty<bool> DisabledProperty =
        AvaloniaProperty.Register<FileDropZone, bool>(nameof(Disabled));

    /// <summary>
    ///     Runs with the <see cref="DroppedContent" /> of every drop.
    /// </summary>
    public static readonly StyledProperty<ICommand?> DroppedCommandProperty =
        AvaloniaProperty.Register<FileDropZone, ICommand?>(nameof(DroppedCommand));

    /// <summary>
    ///     What stands over the text: a <c>PathIcon</c>, an image, a glyph.
    /// </summary>
    public static readonly StyledProperty<object?> IconProperty =
        AvaloniaProperty.Register<FileDropZone, object?>(nameof(Icon), "⬇");

    /// <summary>
    ///     What to drop, such as "Drop .torrent files here".
    /// </summary>
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<FileDropZone, string>(nameof(Text), string.Empty);

    private readonly Border _frame;

    #endregion

    #region "Constructor"

    /// <summary>
    ///     Builds the zone.
    /// </summary>
    public FileDropZone()
    {
        var icon = new ContentPresenter { HorizontalAlignment = HorizontalAlignment.Center, FontSize = 24.0 };
        icon[!ContentPresenter.ContentProperty] = this[!IconProperty];

        var text = new TextBlock { TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center };
        text[!TextBlock.TextProperty] = this[!TextProperty];

        _frame = new()
        {
            BorderThickness = new(2.0),
            BorderBrush = Brushes.Gray,
            CornerRadius = new(6.0),
            Padding = new(20.0),
            Background = Brushes.Transparent,
            Child = new StackPanel
            {
                Spacing = 6.0,
                VerticalAlignment = VerticalAlignment.Center,
                Children = { icon, text }
            }
        };
        Content = _frame;

        DragDrop.SetAllowDrop(this, true);
        AddHandler(DragDrop.DragEnterEvent, (_, e) => OnDragOver(e));
        AddHandler(DragDrop.DragOverEvent, (_, e) => OnDragOver(e));
        AddHandler(DragDrop.DragLeaveEvent, (_, _) => Highlight(false));
        AddHandler(DragDrop.DropEvent, (_, e) => OnDrop(e));
    }

    #endregion

    #region "Events"

    /// <summary>
    ///     Raised with what every drop carried.
    /// </summary>
    public event EventHandler<DroppedContent>? Dropped;

    #endregion

    #region "Properties"

    /// <summary>
    ///     The file extensions taken.
    /// </summary>
    public string? Accept
    {
        get => GetValue(AcceptProperty);
        set => SetValue(AcceptProperty, value);
    }

    /// <summary>
    ///     Whether drops are refused.
    /// </summary>
    public bool Disabled
    {
        get => GetValue(DisabledProperty);
        set => SetValue(DisabledProperty, value);
    }

    /// <summary>
    ///     Runs with the <see cref="DroppedContent" /> of every drop.
    /// </summary>
    public ICommand? DroppedCommand
    {
        get => GetValue(DroppedCommandProperty);
        set => SetValue(DroppedCommandProperty, value);
    }

    /// <summary>
    ///     What stands over the text.
    /// </summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    ///     What to drop.
    /// </summary>
    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    #endregion

    #region "Methods"

    /// <summary>
    ///     Shows the copy cursor while something is dragged over a control.
    /// </summary>
    public static void AcceptCopy(DragEventArgs e)
        => e.DragEffects &= DragDropEffects.Copy;

    /// <summary>
    ///     What a drop carries: the local paths of its files and the lines of its text.
    /// </summary>
    /// <param name="e">The drop.</param>
    /// <param name="accept">The file extensions taken, separated by commas; every file when empty.</param>
    public static DroppedContent Read(DragEventArgs e, string? accept = null)
        => Filter(
            e.DataTransfer.TryGetFiles()?.Select(item => item.TryGetLocalPath()).OfType<string>() ?? [],
            e.DataTransfer.TryGetText(),
            accept);

    /// <summary>
    ///     The paths with an accepted extension and the trimmed non-empty lines of a text.
    /// </summary>
    internal static DroppedContent Filter(IEnumerable<string> paths, string? text, string? accept)
    {
        const StringSplitOptions Options = StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries;

        // Dropped text comes from other programs, so its line breaks are theirs, not this platform's.
        var extensions = accept?.Split(',', Options) ?? [];
        var lines = text?.Split(['\r', '\n'], Options) ?? [];

        return new(
            [.. paths.Where(path => extensions.Length == 0 ||
                                    extensions.Any(extension => path.EndsWith(extension, StringComparison.OrdinalIgnoreCase)))],
            lines);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == DisabledProperty)
        {
            DragDrop.SetAllowDrop(this, !Disabled);
            Opacity = Disabled ? 0.5 : 1.0;
        }
    }

    private void Highlight(bool on)
        => _frame.BorderBrush = on
            ? Brushes.DodgerBlue
            : Brushes.Gray;

    private void OnDragOver(DragEventArgs e)
    {
        if (Disabled)
        {
            e.DragEffects = DragDropEffects.None;

            return;
        }

        AcceptCopy(e);
        Highlight(true);
    }

    private void OnDrop(DragEventArgs e)
    {
        Highlight(false);

        if (Disabled)
        {
            return;
        }

        var content = Read(e, Accept);

        if (content.IsEmpty)
        {
            return;
        }

        e.Handled = true;
        Dropped?.Invoke(this, content);

        if (DroppedCommand is { } command && command.CanExecute(content))
        {
            command.Execute(content);
        }
    }

    #endregion
}
