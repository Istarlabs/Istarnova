#region "Header"

// File: AboutViewTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Avalonia.LogicalTree;
using Istarnova.Avalonia.About;
using Istarnova.Tests.BlazorFluentUI;

#endregion

namespace Istarnova.Tests.Avalonia.About;

public sealed class AboutViewTests
{
    private static readonly AboutData Data = new()
    {
        Name = "qBittorrent Remote",
        Tagline = "Remote control for qBittorrent",
        CopyrightHolder = "Pascal Klose",
        FirstYear = 2017,
        Licence = "MIT License",
        LicenceUrl = "https://example.org/licence",
        RepositoryUrl = "https://example.org/repo/",
        Version = "2.1.0",
        Commit = "0123456789abcdef"
    };

    [Fact]
    public Task AboutView_ShouldShowVersionCommitLicenceAndLibraries_InTheLanguage()
        => HeadlessSession.RunAsync(() =>
        {
            using var _ = new CultureScope("de");
            var view = new AboutView { DataContext = Data };

            var texts = view.GetLogicalDescendants().OfType<TextBlock>().Select(text => text.Text).ToList();
            var links = view.GetLogicalDescendants().OfType<HyperlinkButton>().ToList();

            texts.Should().Contain(["qBittorrent Remote", "Version 2.1.0", "Lizenziert unter der MIT License.", "Verwendete Bibliotheken"]);
            texts.Should().Contain(text => text!.StartsWith("Copyright © 2017–"));
            links.Select(link => link.Content).Should().StartWith(["Build 0123456", "Quellcode", "Vollständiger Lizenztext", "Istarnova"]);
            links[0].NavigateUri.Should().Be(new Uri("https://example.org/repo/commit/0123456789abcdef"));
            AboutView.DialogOptions(Data).Title.Should().Be("Über qBittorrent Remote");
        });

    [Fact]
    public void WithBuildOf_ShouldSplitVersionAndCommit()
    {
        var built = Data.WithBuildOf(typeof(AboutViewTests).Assembly);

        built.Version.Should().NotContain("+");
        (built.CommitUrl is null || built.CommitUrl.StartsWith("https://example.org/repo/commit/")).Should().BeTrue();
        (Data with { Commit = string.Empty }).CommitUrl.Should().BeNull();
    }

    [Fact]
    public void Defaults_ShouldNameIstarnovaFirst_WithItsVersion()
    {
        var istarnova = AboutComponent.Defaults[0];

        istarnova.Name.Should().Be("Istarnova");
        istarnova.Version.Should().NotBeNullOrEmpty().And.NotContain("+");
    }

    [Fact]
    public void Defaults_ShouldNameOnlyWhatTheControlsPackageBringsAlong()
        => AboutComponent.Defaults.Select(component => component.Name).Should().Equal("Istarnova", "Avalonia", ".NET");

    [Fact]
    public void DesktopDefaults_ShouldAddTheDesktopLibrariesAndFontAwesomesAttribution()
        => AboutComponent.DesktopDefaults.Select(component => component.Name).Should()
            .Equal("Istarnova", "Avalonia", ".NET", "CommunityToolkit.Mvvm", "Svg.Skia", "Font Awesome Free");
}
