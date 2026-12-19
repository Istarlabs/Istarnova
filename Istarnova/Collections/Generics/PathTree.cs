#region "Header"

// File: PathTree.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Collections.ObjectModel;
using Istarnova.Generics.Comparer;

#endregion

namespace Istarnova.Collections.Generics;

/// <summary>
///     A flat list of items with paths (<c>Season 1/Episode 2.mkv</c>: a torrent's files, an archive's entries) as a tree
///     of folders for a tree view. Updating with the same paths keeps every node, so expanded folders stay expanded and a
///     refresh only changes values; the tree is rebuilt only when paths were added, removed or renamed. After every
///     update the folders are summed up from the inside out (<see cref="PathTreeAggregate" /> has the usual sums).
/// </summary>
/// <typeparam name="TNode">The application's node, usually a view model.</typeparam>
/// <typeparam name="TItem">The item a file stands for.</typeparam>
public sealed class PathTree<TNode, TItem> where TNode : class, IPathTreeNode<TNode>
{
    #region "Fields"

    private readonly Action<TNode>? _aggregateFolder;
    private readonly Action<TNode, TItem> _applyItem;
    private readonly Func<string, string, TNode> _createFolder;
    private readonly Func<string, string, TItem, TNode> _createFile;
    private readonly Dictionary<string, TNode> _files = [];
    private readonly Dictionary<string, TNode> _folders = [];
    private readonly IComparer<TNode> _order;
    private readonly Func<TItem, string> _pathSelector;
    private readonly char _separator;

    #endregion

    #region "Constructor"

    /// <summary>
    ///     A tree that builds its nodes through the application.
    /// </summary>
    /// <param name="pathSelector">The item's path, segments separated by <paramref name="separator" />.</param>
    /// <param name="createFolder">Creates a folder node from its name and path.</param>
    /// <param name="createFile">Creates a file node from its name, path and item.</param>
    /// <param name="applyItem">Shows an item's current values on its file node; called on every update.</param>
    /// <param name="aggregateFolder">
    ///     Sums up a folder from its children, which are already summed up; called on every update. None when folders
    ///     show nothing of their own.
    /// </param>
    /// <param name="order">The order of siblings; by default folders first, then the names in natural order.</param>
    /// <param name="separator">What separates the segments of a path.</param>
    public PathTree(Func<TItem, string> pathSelector, Func<string, string, TNode> createFolder,
        Func<string, string, TItem, TNode> createFile, Action<TNode, TItem> applyItem,
        Action<TNode>? aggregateFolder = null, IComparer<TNode>? order = null, char separator = '/')
    {
        ArgumentNullException.ThrowIfNull(pathSelector);
        ArgumentNullException.ThrowIfNull(createFolder);
        ArgumentNullException.ThrowIfNull(createFile);
        ArgumentNullException.ThrowIfNull(applyItem);

        _pathSelector = pathSelector;
        _createFolder = createFolder;
        _createFile = createFile;
        _applyItem = applyItem;
        _aggregateFolder = aggregateFolder;
        _order = order ?? Comparer<TNode>.Create(static (left, right) => left.IsFolder != right.IsFolder
            ? left.IsFolder ? -1 : 1
            : AlphanumComparator.Instance.Compare(left.Name, right.Name));
        _separator = separator;
    }

    #endregion

    #region "Properties"

    /// <summary>
    ///     The top-level files and folders, what a tree view binds to.
    /// </summary>
    public ObservableCollection<TNode> Roots { get; } = [];

    #endregion

    #region "Methods"

    /// <summary>
    ///     Empties the tree.
    /// </summary>
    public void Clear()
    {
        _files.Clear();
        _folders.Clear();
        Roots.Clear();
    }

    /// <summary>
    ///     The file node of an item's path.
    /// </summary>
    /// <param name="path">The item's path, as the path selector gives it.</param>
    /// <param name="node">The node, when there is one.</param>
    public bool TryGetFile(string path, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out TNode? node)
        => _files.TryGetValue(path, out node);

    /// <summary>
    ///     Shows the items: rebuilds the tree when their paths changed, then applies every item to its file and sums up
    ///     the folders. An item whose path repeats an earlier one's is left out.
    /// </summary>
    /// <param name="items">The items.</param>
    public void Update(IReadOnlyList<TItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        if (!HasSamePaths(items))
        {
            Rebuild(items);
        }

        // Indexed loops: this runs on every refresh, and foreach over the interface would box an enumerator.
        for (var index = 0; index < items.Count; index++)
        {
            var item = items[index];

            if (_files.TryGetValue(_pathSelector(item), out var node))
            {
                _applyItem(node, item);
            }
        }

        if (_aggregateFolder is not null)
        {
            Aggregate(Roots);
        }
    }

    private void Aggregate(ObservableCollection<TNode> nodes)
    {
        for (var index = 0; index < nodes.Count; index++)
        {
            var node = nodes[index];

            if (node.IsFolder)
            {
                Aggregate(node.Children);
                _aggregateFolder!(node);
            }
        }
    }

    private bool HasSamePaths(IReadOnlyList<TItem> items)
    {
        if (items.Count != _files.Count)
        {
            return false;
        }

        for (var index = 0; index < items.Count; index++)
        {
            if (!_files.ContainsKey(_pathSelector(items[index])))
            {
                return false;
            }
        }

        return true;
    }

    private void Rebuild(IReadOnlyList<TItem> items)
    {
        Clear();

        foreach (var item in items)
        {
            var path = _pathSelector(item);

            if (_files.ContainsKey(path))
            {
                continue;
            }

            var segments = path.Split(_separator, StringSplitOptions.RemoveEmptyEntries);

            if (segments.Length == 0)
            {
                continue;
            }

            var siblings = Roots;
            var folderPath = string.Empty;

            for (var depth = 0; depth < segments.Length - 1; depth++)
            {
                folderPath = depth == 0 ? segments[0] : $"{folderPath}{_separator}{segments[depth]}";

                if (!_folders.TryGetValue(folderPath, out var folder))
                {
                    folder = _createFolder(segments[depth], folderPath);
                    _folders[folderPath] = folder;
                    siblings.Add(folder);
                }

                siblings = folder.Children;
            }

            var file = _createFile(segments[^1], string.Join(_separator, segments), item);
            _files[path] = file;
            siblings.Add(file);
        }

        Sort(Roots);
    }

    private void Sort(ObservableCollection<TNode> nodes)
    {
        if (nodes.Count > 1)
        {
            TNode[] sorted = [.. nodes];
            Array.Sort(sorted, _order);
            nodes.Clear();

            foreach (var node in sorted)
            {
                nodes.Add(node);
            }
        }

        foreach (var node in nodes)
        {
            if (node.IsFolder)
            {
                Sort(node.Children);
            }
        }
    }

    #endregion
}
