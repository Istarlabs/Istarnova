#region "Header"

// File: AboutView.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Istarnova.Avalonia.Dialogs;

#endregion

namespace Istarnova.Avalonia.About;

/// <summary>
///     The "About" page, laid out as in our Godot and KDE apps: icon, name, tagline, version, the build's commit, copyright,
///     licence, source code and the libraries used. Its data is its <see cref="Data" />, or the data context when that is
///     an <see cref="AboutData" />, so <c>dialogService.ShowDialogAsync&lt;AboutView&gt;(data)</c> shows it as a dialog.
/// </summary>
public sealed class AboutView : UserControl
{
    #region "Fields"

    /// <summary>
    ///     What the page shows.
    /// </summary>
    public static readonly StyledProperty<AboutData?> DataProperty =
        AvaloniaProperty.Register<AboutView, AboutData?>(nameof(Data));

    #endregion

    #region "Properties"

    /// <summary>
    ///     What the page shows.
    /// </summary>
    public AboutData? Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    #endregion

    #region "Methods"

    /// <summary>
    ///     The options to show the page as a dialog: its title and a close button.
    /// </summary>
    public static DialogOptions DialogOptions(AboutData data)
        => new()
        {
            Title = Format(ComponentResources.AboutTitle, data.Name),
            PrimaryAction = DialogResources.Close,
            Width = 520.0
        };

    /// <inheritdoc />
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (Data is null && DataContext is AboutData data)
        {
            Build(data);
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == DataProperty)
        {
            Build(Data);
        }
    }

    private static string Format(string format, params object?[] values)
        => string.Format(CultureInfo.CurrentCulture, format, values);

    private static HyperlinkButton Link(string text, string? url)
        => new()
        {
            Content = text,
            Padding = new(0.0),
            NavigateUri = url is null ? null : new Uri(url),
            IsEnabled = url is not null
        };

    private void Build(AboutData? data)
    {
        if (data is null)
        {
            Content = null;

            return;
        }

        var heading = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Spacing = 4.0 };
        heading.Children.Add(new TextBlock { Text = data.Name, FontSize = 26.0, FontWeight = FontWeight.SemiBold });

        if (data.Tagline is { } tagline)
        {
            heading.Children.Add(new TextBlock { Text = tagline, Opacity = 0.7, TextWrapping = TextWrapping.Wrap });
        }

        var header = new DockPanel();

        if (data.Icon is { } icon)
        {
            var image = new Image { Source = icon, Width = 64.0, Height = 64.0, Margin = new(0.0, 0.0, 16.0, 0.0) };
            DockPanel.SetDock(image, Dock.Left);
            header.Children.Add(image);
        }

        header.Children.Add(heading);

        var year = DateTime.Now.Year;
        var years = data.FirstYear >= year ? $"{year}" : $"{data.FirstYear}–{year}";
        var commit = data.Commit.Length > 7 ? data.Commit[..7] : data.Commit;

        var page = new StackPanel { Spacing = 8.0, Margin = new(4.0) };
        page.Children.Add(header);
        page.Children.Add(new Separator());
        page.Children.Add(new TextBlock { Text = Format(ComponentResources.AboutVersion, data.Version) });

        if (data.CommitUrl is { } commitUrl)
        {
            page.Children.Add(Link(Format(ComponentResources.AboutCommit, commit), commitUrl));
        }

        page.Children.Add(new Separator());
        page.Children.Add(new TextBlock { Text = Format(ComponentResources.AboutCopyrightNotice, years, data.CopyrightHolder) });
        page.Children.Add(new TextBlock { Text = Format(ComponentResources.AboutLicence, data.Licence), TextWrapping = TextWrapping.Wrap });
        page.Children.Add(new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 16.0,
            Children = { Link(ComponentResources.AboutRepository, data.RepositoryUrl), Link(ComponentResources.AboutLicenceFull, data.LicenceUrl) }
        });

        page.Children.Add(new Separator());
        page.Children.Add(new TextBlock { Text = ComponentResources.AboutLibraries, FontWeight = FontWeight.SemiBold });

        var libraries = new Grid { ColumnDefinitions = new("Auto,Auto,*"), ColumnSpacing = 16.0, RowSpacing = 4.0 };

        for (var index = 0; index < data.Components.Count; index++)
        {
            var component = data.Components[index];
            libraries.RowDefinitions.Add(new(GridLength.Auto));
            AddCell(Link(component.Name, component.Url), 0);
            AddCell(new TextBlock { Text = component.Version ?? string.Empty, Opacity = 0.7, VerticalAlignment = VerticalAlignment.Center }, 1);
            AddCell(new TextBlock { Text = component.Licence, Opacity = 0.7, VerticalAlignment = VerticalAlignment.Center }, 2);

            void AddCell(Control cell, int column)
            {
                Grid.SetRow(cell, index);
                Grid.SetColumn(cell, column);
                libraries.Children.Add(cell);
            }
        }

        page.Children.Add(libraries);
        Content = new ScrollViewer { Content = page };
    }

    #endregion
}
