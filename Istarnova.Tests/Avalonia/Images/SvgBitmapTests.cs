#region "Header"

// File: SvgBitmapTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Text;
using Istarnova.Avalonia.Images;
using SkiaSharp;

#endregion

namespace Istarnova.Tests.Avalonia.Images;

public sealed class SvgBitmapTests
{
    private const int Size = 64;

    // Twice as wide as high: fitted into the square, it leaves a quarter empty above and below.
    private const string WideRectangle =
        """<svg xmlns="http://www.w3.org/2000/svg" width="20" height="10"><rect width="20" height="10" fill="#ff0000"/></svg>""";

    [Fact]
    public void RenderPng_ShouldFitThePictureCentredIntoTheSquare()
    {
        using var svg = new MemoryStream(Encoding.UTF8.GetBytes(WideRectangle));

        using var bitmap = SKBitmap.Decode(SvgBitmap.RenderPng(svg, Size));

        bitmap.Width.Should().Be(Size);
        bitmap.Height.Should().Be(Size);
        bitmap.GetPixel(Size / 2, Size / 2).Should().Be(SKColors.Red);
        bitmap.GetPixel(Size / 2, 4).Alpha.Should().Be(0);
        bitmap.GetPixel(Size / 2, Size - 4).Alpha.Should().Be(0);
    }

    [Fact]
    public void RenderPng_ShouldRefuseAStreamWithoutSvg()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("not an svg"));

        var render = () => SvgBitmap.RenderPng(stream, Size);

        render.Should().Throw<Exception>();
    }
}
