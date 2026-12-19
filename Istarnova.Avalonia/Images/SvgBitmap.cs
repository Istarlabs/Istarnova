#region "Header"

// File: SvgBitmap.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Media.Imaging;
using Avalonia.Platform;
using SkiaSharp;
using Svg.Skia;

#endregion

namespace Istarnova.Avalonia.Images;

/// <summary>
///     An SVG drawn into a bitmap, for an application icon on the About page or a window: Avalonia has no SVG image of
///     its own. Drawn through Svg.Skia on the SkiaSharp that Avalonia already brings.
/// </summary>
public static class SvgBitmap
{
    #region "Methods"

    /// <summary>
    ///     Draws an SVG into a square bitmap, the picture centred and scaled to fit.
    /// </summary>
    /// <param name="svg">The SVG document.</param>
    /// <param name="size">The edge in pixels; twice the shown size keeps it sharp on a scaled screen.</param>
    /// <exception cref="InvalidDataException">The stream holds no readable SVG.</exception>
    public static Bitmap Load(Stream svg, int size)
    {
        using var png = new MemoryStream(RenderPng(svg, size));

        return new Bitmap(png);
    }

    /// <summary>
    ///     Draws an SVG resource of the application into a square bitmap.
    /// </summary>
    /// <param name="resource">The resource, such as <c>avares://myapp/Assets/icon.svg</c>.</param>
    /// <param name="size">The edge in pixels.</param>
    public static Bitmap Load(Uri resource, int size)
    {
        using var stream = AssetLoader.Open(resource);

        return Load(stream, size);
    }

    // Skia only, so the drawing can be checked without a rendering platform.
    internal static byte[] RenderPng(Stream svg, int size)
    {
        ArgumentNullException.ThrowIfNull(svg);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);

        using var document = new SKSvg();
        var picture = document.Load(svg) ?? throw new InvalidDataException("The stream holds no readable SVG.");
        var bounds = picture.CullRect;
        var scale = Math.Min(size / bounds.Width, size / bounds.Height);

        using var surface = SKSurface.Create(new SKImageInfo(size, size, SKColorType.Bgra8888, SKAlphaType.Premul));
        var canvas = surface.Canvas;
        canvas.Clear(SKColors.Transparent);
        canvas.Translate((size - bounds.Width * scale) / 2f, (size - bounds.Height * scale) / 2f);
        canvas.Scale(scale);
        canvas.Translate(-bounds.Left, -bounds.Top);
        canvas.DrawPicture(picture);

        using var image = surface.Snapshot();
        using var png = image.Encode(SKEncodedImageFormat.Png, 100);

        return png.ToArray();
    }

    #endregion
}
