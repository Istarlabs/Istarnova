#region "Header"

// File: ShelfSlotRepository.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Tests.SourceGenerator.Controller.Repositories;

/// <summary>
///     Keeps the slots in memory.
/// </summary>
public sealed class ShelfSlotRepository : IShelfSlotRepository
{
    #region "Properties"

    public int Count
        => Slots.Count;

    public List<ShelfSlot> Slots { get; } = [];

    public ShelfSlot? this[int key1, int key2]
        => Slots.Find(slot => slot.ShelfId == key1 && slot.Position == key2);

    #endregion

    #region "Methods"

    public Task<bool> CreateAsync(ShelfSlot item, CancellationToken cancellationToken = default)
    {
        Slots.Add(item);

        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(ShelfSlot item, CancellationToken cancellationToken = default)
        => Task.FromResult(Slots.Remove(item));

    public Task<bool> DeleteByIdAsync(int key1, int key2, CancellationToken cancellationToken = default)
        => Task.FromResult(Slots.RemoveAll(slot => slot.ShelfId == key1 && slot.Position == key2) > 0);

    public Task<List<ShelfSlot>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(Slots);

    public Task<ShelfSlot?> GetAsync(int key1, int key2, CancellationToken cancellationToken = default)
        => Task.FromResult(this[key1, key2]);

    public Task<bool> UpdateAsync(ShelfSlot item, CancellationToken cancellationToken = default)
        => Task.FromResult(Slots.Contains(item));

    #endregion
}
