#region "Header"

// File: AlphanumComparator.cs
// Created 2026/03/06
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Generics.Comparer;

/// <summary>
///     Alphanumeric string comparer that handles numbers naturally (e.g., "file10" comes after "file2").
///     Based on Dave Koelle's Alphanum algorithm (https://www.davekoelle.com/alphanum.html), span-based.
/// </summary>
public sealed class AlphanumComparator : IComparer<string?>
{
    #region "Constants"

    private static readonly AlphanumComparator SInstance = new();

    #endregion

    #region "Properties"

    /// <summary>
    ///     Gets the singleton instance of the AlphanumComparator.
    /// </summary>
    public static AlphanumComparator Instance => SInstance;

    #endregion

    #region "Methods"

    /// <summary>
    ///     A comparer that orders items naturally by a text of theirs, also usable as a non-generic
    ///     <see cref="System.Collections.IComparer" /> (a data grid column's custom sort).
    /// </summary>
    /// <param name="keySelector">The text to sort by.</param>
    public static AlphanumComparator<T> For<T>(Func<T, string?> keySelector)
    {
        ArgumentNullException.ThrowIfNull(keySelector);

        return new AlphanumComparator<T>(keySelector);
    }

    /// <summary>
    ///     Compares two strings alphanumerically.
    /// </summary>
    /// <param name="s1">First string to compare</param>
    /// <param name="s2">Second string to compare</param>
    /// <returns>A signed integer that indicates the relative values of s1 and s2</returns>
    public int Compare(string? s1, string? s2)
    {
        // Handle null cases using modern pattern matching
        return (s1, s2) switch
        {
            (null, null) => 0,
            (null, var _) => -1,
            (var _, null) => 1,
            var _ => CompareCore(s1.AsSpan(), s2.AsSpan()),
        };
    }

    private static int CompareChunks(ReadOnlySpan<char> chunk1, ReadOnlySpan<char> chunk2)
    {
        var first1 = chunk1[0];
        var first2 = chunk2[0];

        // Both chunks are numeric
        if ((char.IsAsciiDigit(first1) || IsFullWidthDigit(first1)) &&
            (char.IsAsciiDigit(first2) || IsFullWidthDigit(first2)))
        {
            return CompareNumericChunks(chunk1, chunk2);
        }

        // Both chunks are alphabetic - use ordinal comparison for performance
        return chunk1.CompareTo(chunk2, StringComparison.Ordinal);
    }

    private static int CompareCore(ReadOnlySpan<char> s1, ReadOnlySpan<char> s2)
    {
        int thisMarker = 0, thatMarker = 0;

        while (thisMarker < s1.Length || thatMarker < s2.Length)
        {
            if (thisMarker >= s1.Length)
            {
                return -1;
            }

            if (thatMarker >= s2.Length)
            {
                return 1;
            }

            // Extract chunks using spans for better performance
            var thisChunk = ExtractChunk(s1, ref thisMarker);
            var thatChunk = ExtractChunk(s2, ref thatMarker);

            // Compare chunks
            var result = CompareChunks(thisChunk, thatChunk);
            if (result != 0)
            {
                return result;
            }
        }

        return 0;
    }

    private static int CompareNumericChunks(ReadOnlySpan<char> chunk1, ReadOnlySpan<char> chunk2)
    {
        // Without leading zeros the longer number is always the larger one, so nothing has to be parsed
        var digits1 = chunk1.TrimStart("0\uFF10");
        var digits2 = chunk2.TrimStart("0\uFF10");

        if (digits1.Length != digits2.Length)
        {
            return digits1.Length.CompareTo(digits2.Length);
        }

        for (var i = 0; i < digits1.Length; i++)
        {
            var difference = GetDigitValue(digits1[i]) - GetDigitValue(digits2[i]);

            if (difference != 0)
            {
                return difference;
            }
        }

        return 0;
    }

    private static ReadOnlySpan<char> ExtractChunk(ReadOnlySpan<char> source, ref int marker)
    {
        var start = marker;
        var firstChar = source[marker];
        var isNumeric = char.IsAsciiDigit(firstChar) || IsFullWidthDigit(firstChar);

        marker++;

        // Continue while characters are of the same type (numeric or alphabetic)
        while (marker < source.Length)
        {
            var currentChar = source[marker];
            var currentIsNumeric = char.IsAsciiDigit(currentChar) || IsFullWidthDigit(currentChar);

            if (isNumeric != currentIsNumeric)
            {
                break;
            }

            marker++;
        }

        return source[start..marker];
    }

    private static int GetDigitValue(char c) =>
        IsFullWidthDigit(c) ? c - '\uFF10' : c - '0';

    /// <summary>
    ///     Checks if a character is a full-width digit (U+FF10 to U+FF19).
    /// </summary>
    /// <param name="c">Character to check</param>
    /// <returns>True if the character is a full-width digit</returns>
    private static bool IsFullWidthDigit(char c) => c is >= '\uFF10' and <= '\uFF19';

    #endregion
}
