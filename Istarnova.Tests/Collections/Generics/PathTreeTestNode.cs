#region "Header"

// File: PathTreeTestNode.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections.ObjectModel;
using Istarnova.Collections.Generics;

#endregion

namespace Istarnova.Tests.Collections.Generics;

/// <summary>
///     A node as an application's view model would be, for <see cref="PathTreeTests" />.
/// </summary>
public sealed class PathTreeTestNode(string name, string path, bool isFolder) : IPathTreeNode<PathTreeTestNode>
{
    public string Name { get; } = name;

    public string Path { get; } = path;

    public bool IsFolder { get; } = isFolder;

    public ObservableCollection<PathTreeTestNode> Children { get; } = [];

    public long Size { get; set; }

    public double Progress { get; set; }

    public string? Priority { get; set; }
}
