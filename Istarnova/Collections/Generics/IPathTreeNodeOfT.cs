#region "Header"

// File: IPathTreeNodeOfT.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections;
using System.Collections.ObjectModel;

#endregion

namespace Istarnova.Collections.Generics;

/// <summary>
///     A file or folder of a <see cref="PathTree{TNode,TItem}" />: the application's own node (usually a view model)
///     with what the tree needs to build itself.
/// </summary>
/// <typeparam name="TNode">The node itself.</typeparam>
public interface IPathTreeNode<TNode> : IPathTreeNode where TNode : class, IPathTreeNode<TNode>
{
    #region "Properties"

    /// <summary>
    ///     The files and folders inside a folder; empty for a file. The tree fills it.
    /// </summary>
    ObservableCollection<TNode> Children { get; }

    /// <inheritdoc />
    IEnumerable IPathTreeNode.ChildNodes
        => Children;

    #endregion
}
