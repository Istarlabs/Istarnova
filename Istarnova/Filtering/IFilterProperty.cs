#region "Header"

// File: IFilterProperty.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Filtering;

/// <summary>
///     What a filter editor needs of a <see cref="FilterProperty{TItem}" />, without its item type: a desktop control,
///     which XAML cannot give a type argument, edits rules through it.
/// </summary>
public interface IFilterProperty
{
    #region "Properties"

    /// <summary>
    ///     Decides operators and editor.
    /// </summary>
    FilterKind Kind { get; }

    /// <summary>
    ///     Identifies the property in a <see cref="FilterRule" />.
    /// </summary>
    string Name { get; }

    /// <summary>
    ///     What the user sees.
    /// </summary>
    string Title { get; }

    #endregion
}
