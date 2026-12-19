#region "Header"

// File: Banner.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Tests.AvaloniaEfCore;

/// <summary>
///     The record of the desktop CRUD tests.
/// </summary>
public sealed class Banner
{
    #region "Properties"

    public int BannerId { get; set; }

    public string Name { get; set; } = string.Empty;

    #endregion
}
