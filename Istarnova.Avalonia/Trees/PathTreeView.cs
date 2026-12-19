#region "Header"

// File: PathTreeView.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Istarnova.Collections.Generics;

#endregion

namespace Istarnova.Avalonia.Trees;

/// <summary>
///     A tree view of a <see cref="PathTree{TNode,TItem}" />: bind <c>ItemsSource</c> to its <c>Roots</c>. Without an
///     <c>ItemTemplate</c> of its own it shows every node with a folder or file sign and its name; an application's
///     template for its node type still nests through the same children.
/// </summary>
public class PathTreeView : TreeView
{
    #region "Constructor"

    /// <summary>
    ///     Makes the view with its default template.
    /// </summary>
    public PathTreeView()
        => ItemTemplate = new FuncTreeDataTemplate<IPathTreeNode>(
            (node, _) => new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6.0,
                Children =
                {
                    new TextBlock { Text = node.IsFolder ? "📁" : "📄" },
                    new TextBlock { Text = node.Name }
                }
            },
            node => node.ChildNodes);

    #endregion

    #region "Properties"

    protected override Type StyleKeyOverride => typeof(TreeView);

    #endregion
}
