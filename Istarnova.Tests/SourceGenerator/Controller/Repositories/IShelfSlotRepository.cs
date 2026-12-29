#region "Header"

// File: IShelfSlotRepository.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.EfCore.Repositories;
using Istarnova.SourceGenerator.Attributes.Controller;

#endregion

namespace Istarnova.Tests.SourceGenerator.Controller.Repositories;

/// <summary>
///     A repository with a key of two parts, behind a route whose constraint contains a backslash.
/// </summary>
[GenerateApiController(AuthRequired = false, Route = @"api/{library:regex(^\w+$)}/slots")]
public interface IShelfSlotRepository : IRepository<ShelfSlot, int, int>;
