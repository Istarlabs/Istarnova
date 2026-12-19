#region "Header"

// File: JsonSettingsStoreTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.IO;
using Istarnova.IO.Settings;

#endregion

namespace Istarnova.Tests.IO;

public sealed class JsonSettingsStoreTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"istarnova-settings-{Guid.NewGuid():N}");

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Fact]
    public async Task SaveAndLoad_ShouldRoundTrip_IntoANewFolder_WithoutATemporaryFileLeft()
    {
        var path = Path.Combine(_folder, "nested", "settings.json");
        var store = new JsonSettingsStore<TestSettings>(path, TestSettingsJsonContext.Default.TestSettings);

        store.Save(new TestSettings { Name = "tower", Interval = 5 });
        store.Load().Should().BeEquivalentTo(new TestSettings { Name = "tower", Interval = 5 });

        await store.SaveAsync(new TestSettings { Name = "hetzner" }, TestContext.Current.CancellationToken);
        store.Load().Name.Should().Be("hetzner");
        File.Exists(path + ".tmp").Should().BeFalse();
    }

    [Fact]
    public void Load_ShouldGiveTheDefaults_WhenTheFileIsMissingOrBroken()
    {
        var path = Path.Combine(_folder, "settings.json");
        var store = new JsonSettingsStore<TestSettings>(path, TestSettingsJsonContext.Default.TestSettings);

        store.Load().Interval.Should().Be(2);

        Directory.CreateDirectory(_folder);
        File.WriteAllText(path, "{ not json");
        store.Load().Interval.Should().Be(2);
    }

    [Fact]
    public void ForApplication_ShouldUseTheConfigurationFolder()
        => JsonSettingsStore<TestSettings>.ForApplication("istarnova-test", TestSettingsJsonContext.Default.TestSettings)
            .FilePath.Should().Be(Path.Combine(AppPaths.ConfigurationDirectory("istarnova-test"), "settings.json"));
}
