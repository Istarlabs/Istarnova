#region "Header"

// File: IPathTreeNode.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections;

#endregion

namespace Istarnova.Collections.Generics;

/// <summary>
///     A node of a <see cref="PathTree{TNode,TItem}" /> without its type, for a view that shows any tree: XAML cannot give
///     a template a type argument. <see cref="IPathTreeNode{TNode}" /> implements it.
/// </summary>
public interface IPathTreeNode
{
    #region "Properties"

    /// <summary>
    ///     The files and folders inside a folder; empty for a file.
    /// </summary>
    IEnumerable ChildNodes { get; }

    /// <summary>
    ///     Whether this is a folder, whose values come from its children.
    /// </summary>
    bool IsFolder { get; }

    /// <summary>
    ///     The last segment of the path: the file or folder name.
    /// </summary>
    string Name { get; }

    #endregion
}
