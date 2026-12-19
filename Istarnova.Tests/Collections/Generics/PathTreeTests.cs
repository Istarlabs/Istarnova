#region "Header"

// File: PathTreeTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Collections.Generics;

#endregion

namespace Istarnova.Tests.Collections.Generics;

public sealed class PathTreeTests
{
    private static readonly (string Path, long Size, double Progress, string Priority)[] Files =
    [
        ("Ueki/Episode 10.mkv", 300L, 1.0, "normal"),
        ("Ueki/Episode 2.mkv", 100L, 0.0, "high"),
        ("Ueki/Extras/Opening.mkv", 100L, 1.0, "normal"),
    ];

    private static PathTree<PathTreeTestNode, (string Path, long Size, double Progress, string Priority)> CreateTree()
        => new(
            file => file.Path,
            (name, path) => new PathTreeTestNode(name, path, isFolder: true),
            (name, path, _) => new PathTreeTestNode(name, path, isFolder: false),
            (node, file) =>
            {
                node.Size = file.Size;
                node.Progress = file.Progress;
                node.Priority = file.Priority;
            },
            folder =>
            {
                folder.Size = PathTreeAggregate.Sum(folder.Children, child => child.Size);
                folder.Progress = PathTreeAggregate.WeightedAverage(folder.Children, child => child.Progress,
                    child => child.Size);
                folder.Priority = PathTreeAggregate.TryGetCommonValue(folder.Children, child => child.Priority,
                    out var common)
                    ? common
                    : null;
            });

    [Fact]
    public void Update_ShouldNestFolders_FoldersFirstThenNaturalOrder()
    {
        var tree = CreateTree();

        tree.Update(Files);

        var root = tree.Roots.Should().ContainSingle().Subject;
        root.Name.Should().Be("Ueki");
        root.Children.Select(child => child.Name).Should().Equal("Extras", "Episode 2.mkv", "Episode 10.mkv");
        root.Children[0].Path.Should().Be("Ueki/Extras");
        tree.TryGetFile("Ueki/Extras/Opening.mkv", out var opening).Should().BeTrue();
        opening!.Path.Should().Be("Ueki/Extras/Opening.mkv");
    }

    [Fact]
    public void Update_ShouldSumUpFolders_FromTheInsideOut()
    {
        var tree = CreateTree();

        tree.Update(Files);

        var root = tree.Roots[0];
        root.Size.Should().Be(500L);
        root.Progress.Should().BeApproximately(0.8, 0.001);
        root.Priority.Should().BeNull();
        root.Children[0].Priority.Should().Be("normal");
    }

    [Fact]
    public void Update_ShouldKeepTheNodes_WhenOnlyValuesChange()
    {
        var tree = CreateTree();
        tree.Update(Files);
        var root = tree.Roots[0];

        tree.Update([.. Files.Select(file => file with { Progress = 1.0 })]);

        tree.Roots[0].Should().BeSameAs(root);
        root.Progress.Should().BeApproximately(1.0, 0.001);
    }

    [Fact]
    public void Update_ShouldRebuild_WhenAPathChanged()
    {
        var tree = CreateTree();
        tree.Update(Files);
        var root = tree.Roots[0];

        tree.Update([.. Files.Select(file => file with { Path = file.Path.Replace("Ueki", "Law of Ueki") })]);

        tree.Roots[0].Should().NotBeSameAs(root);
        tree.Roots[0].Name.Should().Be("Law of Ueki");
    }

    [Fact]
    public void Update_ShouldLeaveOutARepeatedPath_AndEmptySegments()
    {
        var tree = CreateTree();

        tree.Update([("/a//b.txt", 1L, 0.0, "x"), ("/a//b.txt", 2L, 0.0, "x"), ("", 3L, 0.0, "x")]);

        tree.Roots.Should().ContainSingle().Which.Children.Should().ContainSingle()
            .Which.Path.Should().Be("a/b.txt");
    }

    [Fact]
    public void TryGetCommonValue_ShouldReportNoValue_ForNoChildren()
    {
        PathTreeAggregate.TryGetCommonValue(new List<PathTreeTestNode>(), node => node.Priority, out _)
            .Should().BeFalse();
        PathTreeAggregate.WeightedAverage(new List<PathTreeTestNode>(), node => node.Progress, node => node.Size)
            .Should().Be(0.0);
    }
}
