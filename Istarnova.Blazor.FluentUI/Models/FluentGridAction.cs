#region "Header"

// File: FluentGridAction.cs
// Created 2026/10/23
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

using NetEscapades.EnumGenerators;

namespace Istarnova.Blazor.FluentUI.Models;

/// <summary>
///     What a grid row's action button asks for (the Avalonia view models offer commands instead).
/// </summary>
[EnumExtensions]
public enum FluentGridAction
{
    Add = 0,
    Edit = 1,
    Delete = 2
}
