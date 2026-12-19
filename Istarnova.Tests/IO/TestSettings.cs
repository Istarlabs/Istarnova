#region "Header"

// File: TestSettings.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Tests.IO;

/// <summary>
///     Settings as an application keeps them, for <see cref="JsonSettingsStoreTests" />.
/// </summary>
public sealed class TestSettings
{
    public string? Name { get; set; }

    public int Interval { get; set; } = 2;
}
