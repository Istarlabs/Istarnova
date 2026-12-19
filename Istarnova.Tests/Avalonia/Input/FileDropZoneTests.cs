#region "Header"

// File: FileDropZoneTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Istarnova.Avalonia.Input;

#endregion

namespace Istarnova.Tests.Avalonia.Input;

public sealed class FileDropZoneTests
{
    [Fact]
    public void Filter_ShouldKeepAcceptedFiles_AndTheLinesOfAnyPlatformsText()
    {
        var content = FileDropZone.Filter(
            ["/home/a.torrent", "/home/b.TORRENT", "/home/c.txt"],
            "magnet:?xt=one\r\n  \r\nmagnet:?xt=two\n",
            " .torrent , ");

        content.Paths.Should().Equal("/home/a.torrent", "/home/b.TORRENT");
        content.Lines.Should().Equal("magnet:?xt=one", "magnet:?xt=two");
        content.IsEmpty.Should().BeFalse();
    }

    [Fact]
    public void Filter_ShouldTakeEveryFile_WithoutAccept()
        => FileDropZone.Filter(["/a", "/b.c"], null, null).Should()
            .BeEquivalentTo(new DroppedContent(["/a", "/b.c"], []));
}
