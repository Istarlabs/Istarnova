#region "Header"

// File: BannerRepository.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.EfCore.Repositories;

#endregion

namespace Istarnova.Tests.AvaloniaEfCore;

/// <summary>
///     An in-memory repository that records what it was asked to do.
/// </summary>
public sealed class BannerRepository : IRepository<Banner, int>, IQueryableRepository<Banner>, ISearchQueryableRepository<Banner>
{
    #region "Properties"

    public List<Banner> Banners { get; } = [new() { BannerId = 1, Name = "Amber" }, new() { BannerId = 2, Name = "Kaeya" }];

    public List<string> Calls { get; } = [];

    public int Count
        => Banners.Count;

    public int Disposed { get; private set; }

    /// <summary>
    ///     Thrown by every call when set.
    /// </summary>
    public Exception? Failure { get; set; }

    public Banner? this[int id]
        => Banners.FirstOrDefault(banner => banner.BannerId == id);

    public Func<(IDisposable Context, IQueryable<Banner> Query)> CreateQuery
        => () => (new Handle(this), Fail() ?? Banners.AsQueryable());

    public Func<string, (IDisposable Context, IQueryable<Banner> Query)> CreateSearchQuery
        => term =>
        {
            Calls.Add($"search {term}");

            return (new Handle(this), Fail() ?? Banners.Where(banner => banner.Name.Contains(term)).AsQueryable());
        };

    #endregion

    #region "Methods"

    public Task<bool> CreateAsync(Banner item, CancellationToken cancellationToken = default)
        => Record($"create {item.Name}");

    public Task<bool> DeleteAsync(Banner item, CancellationToken cancellationToken = default)
        => Record($"delete {item.Name}");

    public Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken = default)
        => Record($"delete {id}");

    public Task<List<Banner>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(Banners);

    public Task<Banner?> GetAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(Banners.FirstOrDefault(banner => banner.BannerId == id));

    public Task<bool> UpdateAsync(Banner item, CancellationToken cancellationToken = default)
        => Record($"update {item.Name}");

    private IQueryable<Banner>? Fail()
        => Failure is null ? null : throw Failure;

    private Task<bool> Record(string call)
    {
        Fail();
        Calls.Add(call);

        return Task.FromResult(true);
    }

    #endregion

    private sealed class Handle(BannerRepository owner) : IDisposable
    {
        public void Dispose()
            => owner.Disposed++;
    }
}
