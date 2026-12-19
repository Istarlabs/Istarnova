#region "Header"

// File: AppPathsTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.IO;

#endregion

namespace Istarnova.Tests.IO;

public sealed class AppPathsTests
{
    [Fact]
    public void Directories_ShouldEndInTheApplicationsFolder()
    {
        AppPaths.ConfigurationDirectory("klosezilla").Should().EndWith($"{Path.DirectorySeparatorChar}klosezilla");
        AppPaths.DataDirectory("klosezilla").Should().EndWith($"{Path.DirectorySeparatorChar}klosezilla");
        AppPaths.CacheDirectory("klosezilla").Should().Contain("klosezilla");
    }

    [Fact]
    public void Directories_ShouldFollowTheXdgDefaults_OnLinux()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "XDG is Linux's");
        Assert.SkipUnless(Environment.GetEnvironmentVariable("XDG_CACHE_HOME") is null, "XDG_CACHE_HOME is set here");

        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        AppPaths.CacheDirectory("app").Should().Be(Path.Combine(home, ".cache", "app"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("a/b")]
    [InlineData("..")]
    public void Directories_ShouldRefuseANameThatIsNotOneFolder(string name)
    {
        var act = () => AppPaths.ConfigurationDirectory(name);

        act.Should().Throw<ArgumentException>();
    }
}
