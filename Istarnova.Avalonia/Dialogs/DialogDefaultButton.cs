#region "Header"

// File: DialogDefaultButton.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using NetEscapades.EnumGenerators;

#endregion

namespace Istarnova.Avalonia.Dialogs;

/// <summary>
///     Which footer button Enter presses.
/// </summary>
[EnumExtensions]
internal enum DialogDefaultButton
{
    /// <summary>
    ///     The primary one: OK, Save.
    /// </summary>
    Primary = 0,

    /// <summary>
    ///     The secondary one, so a confirmation of something that cannot be undone is not given by reflex.
    /// </summary>
    Secondary = 1,

    /// <summary>
    ///     Neither, where Enter belongs to the content: a text of several lines.
    /// </summary>
    None = 2
}
