#region "Header"

// File: GridLayoutJsonContext.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Text.Json.Serialization;

#endregion

namespace Istarnova.Avalonia.Grids;

/// <summary>
///     The layouts file, read and written without reflection.
/// </summary>
[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(GridLayouts))]
internal sealed partial class GridLayoutJsonContext : JsonSerializerContext;
