#region "Header"

// File: StringExtensions.cs
// Created 2026/08/22
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Text;
using Istarnova.Text.RegularExpression;

#endregion

namespace Istarnova.Extensions;

public static partial class StringExtensions
{
    #region "Constants"

    private static readonly char[] Separator = ['.', '!', '?'];

    #endregion

    #region "Methods"

    /// <param name="str">The string to shorten.</param>
    extension(string str)
    {
        #region "Methods"

        public Uri AsUri() => new(str, UriKind.RelativeOrAbsolute);

        /// <summary>
        ///     Displays a shortened version of the string if it exceeds the maximum allowed characters.
        /// </summary>
        /// <param name="maxAllowedCharacters">The maximum number of characters allowed. Default is 100.</param>
        /// <returns>Returns the original string or a shortened version with "..." appended.</returns>
        public string DisplayShortText(int maxAllowedCharacters = 100)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxAllowedCharacters);

            return str.Length > maxAllowedCharacters
                ? string.Concat(str.AsSpan(0, maxAllowedCharacters), " ...")
                : str;
        }

        public bool ContainsInvariantIgnoreCase(string value)
            => str.NotEmptyOrWhiteSpace() && value.NotEmptyOrWhiteSpace()
                                          && str.Contains(value, StringComparison.InvariantCultureIgnoreCase);

        /// <summary>
        ///     Whether the string ends with the value, compared case-insensitively with the invariant culture.
        ///     False when either of them is null or empty.
        /// </summary>
        /// <param name="value">The text the string should end with.</param>
        public bool EndsWithInvariantIgnoreCase(string value)
            => str.NotEmpty() && value.NotEmpty()
                              && str.EndsWith(value, StringComparison.InvariantCultureIgnoreCase);

        /// <summary>
        ///     Cuts string to given maximal character length by also taking care to not cut a word.
        /// </summary>
        /// <param name="count">The amount of characters the cut string should have. Default is 120.</param>
        /// <returns>Returns a new string having only the maximal length of the specified count.</returns>
        public string LimitOnWordBoundary(int count = 120)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

            if (str.Length <= count - 3)
            {
                return str;
            }

            var span = str.AsSpan();
            var searchLength = count - 3;

            var lastSpaceIndex = span[..searchLength].LastIndexOf(' ');
            if (lastSpaceIndex > 0 && lastSpaceIndex > count - 20)
            {
                // limits the backward search to a max of 20 chars
                return span[..lastSpaceIndex].SpanConcat("...");
            }

            // No space in the last 20 chars, so get all the string minus 3
            return span[..searchLength].SpanConcat("...");
        }

        /// <summary>
        ///     Whether the string starts with the value, compared case-insensitively with the invariant culture.
        ///     False when either of them is null or empty.
        /// </summary>
        /// <param name="value">The text the string should start with.</param>
        public bool StartsWithInvariantIgnoreCase(string value)
            => str.NotEmpty() && value.NotEmpty()
                              && str.StartsWith(value, StringComparison.InvariantCultureIgnoreCase);

        /// <summary>
        ///     Converts a data URL string to a byte array.
        /// </summary>
        /// <returns>Returns a byte array of the decoded data, or an empty array if invalid.</returns>
        public byte[] ToBytes()
        {
            ArgumentNullException.ThrowIfNull(str);

            var span = str.AsSpan();
            var pos = span.IndexOf(',');

            if (pos < 0)
            {
                return [];
            }

            var base64Span = span[(pos + 1)..];

            // Estimate buffer size for base64 decoding
            var maxDecodedLength = (base64Span.Length * 3 + 3) / 4;
            var buffer = maxDecodedLength <= MaxStackAlloc
                ? stackalloc byte[maxDecodedLength]
                : new byte[maxDecodedLength];

            return Convert.TryFromBase64Chars(base64Span, buffer, out var bytesWritten)
                ? [.. buffer[..bytesWritten]]
                : [];
        }

        public bool EqualsIgnoreCase(string cmp) =>
            string.Equals(str, cmp, StringComparison.InvariantCultureIgnoreCase);

        public bool EqualsOrdinal(string cmp) => string.Equals(str, cmp, StringComparison.Ordinal);
        public bool EqualsOrdinalIgnoreCase(string cmp) => string.Equals(str, cmp, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        ///     Splits the string into blocks at the blank lines between them - the shape of a text input made of
        ///     paragraphs. The lines inside a block stay together.
        /// </summary>
        /// <param name="options">Empty blocks are dropped by default.</param>
        public string[] SplitByDoubleNewLine(StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries)
        {
            ArgumentNullException.ThrowIfNull(str);

            return str.Split(Environment.NewLine + Environment.NewLine, options);
        }

        /// <summary>
        ///     Splits the string at its line breaks.
        /// </summary>
        /// <param name="options">Empty lines are dropped by default.</param>
        public string[] SplitByNewLine(StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries)
            => str.SplitBy(StringSplitBy.NewLine, options);

        /// <summary>
        ///     Splits the string at its spaces.
        /// </summary>
        /// <param name="options">Empty parts are dropped by default.</param>
        public string[] SplitBySpace(StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries)
            => str.SplitBy(StringSplitBy.Space, options);

        /// <summary>
        ///     Turns a number of days, as chosen in a filter, into the point in time that many days ago.
        /// </summary>
        /// <returns>The UTC time <c>days</c> days before now, or <c>null</c> when the string is not a whole number.</returns>
        public DateTime? SelectedSince()
            => int.TryParse(str, CultureInfo.InvariantCulture, out var days)
                ? DateTime.UtcNow.AddDays(-days)
                : null;

        #endregion
    }

    extension(ICollection<string> list)
    {
        #region "Methods"

        public string JoinBy(string separator)
            => list.Count == 0 ? string.Empty : string.Join(separator, list);

        public string JoinBy(StringJoinBy joinBy)
            => list.Count == 0 ? string.Empty : string.Join(joinBy.GetSeperatorCharacter(), list);

        public string JoinByNewLine(string? newLine = null)
            => string.Join(newLine ?? Environment.NewLine, list);

        #endregion
    }

    extension(string? text)
    {
        #region "Methods"

        /// <summary>
        ///     Whether the text contains the value, compared ordinally and ignoring case. False when either of them is null or empty.
        /// </summary>
        /// <param name="value">The text to look for.</param>
        public bool ContainsOrdinalIgnoreCase(string? value)
            => text.NotEmpty() && value.NotEmpty()
                               && text.Contains(value, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        ///     Whether the text starts with the value, compared ordinally and ignoring case. False when either of them is null or empty.
        /// </summary>
        /// <param name="value">The text the string should start with.</param>
        public bool StartsWithOrdinalIgnoreCase(string? value)
            => text.NotEmpty() && value.NotEmpty()
                               && text.StartsWith(value, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        ///     Whether the text ends with the value, compared ordinally and ignoring case. False when either of them is null or empty.
        /// </summary>
        /// <param name="value">The text the string should end with.</param>
        public bool EndsWithOrdinalIgnoreCase(string? value)
            => text.NotEmpty() && value.NotEmpty()
                               && text.EndsWith(value, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        ///     The string, or null when it has no characters - for a value that is optional where "" would mean something else.
        /// </summary>
        public string? NullIfEmpty()
            => string.IsNullOrEmpty(text) ? null : text;

        /// <summary>
        ///     The string, or null when it has no characters or only white space.
        /// </summary>
        public string? NullIfWhiteSpace()
            => string.IsNullOrWhiteSpace(text) ? null : text;

        /// <summary>
        ///     The text of an HTML fragment (a feed's description, a mail body) as plain text: scripts, styles and
        ///     comments go, a line-ending tag (<c>br</c>, end of <c>p</c>, <c>div</c>, <c>li</c>, ...) becomes a line
        ///     break, the other tags go, entities are decoded, runs of spaces become one, every line is trimmed.
        /// </summary>
        /// <returns>The plain text; empty for null or white space.</returns>
        public string ToPlainText()
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            var plain = RegularExpressions.RemoveHtmlScriptsRegex().Replace(text, string.Empty);
            plain = RegularExpressions.RemoveHtmlStylesRegex().Replace(plain, string.Empty);
            plain = RegularExpressions.RemoveHtmlCommentsRegex().Replace(plain, string.Empty);
            plain = RegularExpressions.HtmlLineBreakTagRegex().Replace(plain, "\n");
            plain = WebUtility.HtmlDecode(RegularExpressions.RemoveHtmlTagsRegex().Replace(plain, string.Empty));
            plain = RegularExpressions.HorizontalWhiteSpaceRunRegex().Replace(plain, " ");

            var lines = plain.Split('\n');

            for (var index = 0; index < lines.Length; index++)
            {
                lines[index] = lines[index].Trim();
            }

            return string.Join('\n', lines).Trim();
        }

        /// <summary>
        ///     Turns the text back to front, by what a reader sees rather than by char: an emoji made of
        ///     two chars, or a letter followed by a combining accent, stays in one piece.
        /// </summary>
        /// <returns>Returns the reversed text, or an empty string when there is nothing to reverse.</returns>
        public string ReverseText()
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            // Turning the text around keeps its length, so the result is written into its own memory in
            // one pass: take the next text element from the front, copy it to the back.
            return string.Create(text.Length, text, static (destination, source) =>
            {
                var remaining = source.AsSpan();
                var written = destination.Length;

                while (!remaining.IsEmpty)
                {
                    var length = StringInfo.GetNextTextElementLength(remaining);

                    remaining[..length].CopyTo(destination[(written -= length)..]);
                    remaining = remaining[length..];
                }
            });
        }

        #endregion
    }

    extension(string text)
    {
        #region "Methods"

        public string[] SplitByLength(int maxLength)
        {
            var result = new List<string>();
            var idx = 0;

            while (idx < text.Length)
            {
                var length = Math.Min(maxLength, text.Length - idx);
                result.Add(text[idx..length]);
                idx += length;
            }

            return [.. result];
        }

        public string[] SplitText(int maxLength)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return [];
            }

            var sentences = text.Split(Separator, StringSplitOptions.RemoveEmptyEntries);

            if (sentences.Length == 0)
            {
                return text.SplitByLength(maxLength);
            }

            var sb = new StringBuilder();
            var result = new List<string>();

            foreach (var sentence in sentences)
            {
                if (sb.Length + sentence.Length + 1 <= maxLength)
                {
                    if (sb.Length > 0)
                    {
                        sb.Append(' ');
                    }
                }
                else
                {
                    result.Add(sb.ToString());
                    sb.Clear();
                }

                sb.Append(sentence);
            }

            if (sb.Length > 0)
            {
                result.Add(sb.ToString());
            }

            return [.. result];
        }

        #endregion
    }

    /// <summary>
    ///     Extracts the host from a URI string.
    /// </summary>
    /// <param name="uri">The URI string to extract the host from.</param>
    /// <returns>Returns the host part of the URI, or null if the URI is invalid or empty.</returns>
    public static string? GetHostFromUri(this string? uri)
    {
        if (string.IsNullOrWhiteSpace(uri))
        {
            return null;
        }

        return Uri.TryCreate(uri, UriKind.Absolute, out var result) ? result.Host : null;
    }

    public static string SpanConcat(this ReadOnlySpan<char> span, ReadOnlySpan<char> suffix)
    {
        if (span.IsEmpty)
        {
            return suffix.IsEmpty ? string.Empty : new(suffix);
        }

        if (suffix.IsEmpty)
        {
            return new(span);
        }

        var totalLength = span.Length + suffix.Length;

        var result = totalLength <= MaxStackAlloc
            ? stackalloc char[totalLength]
            : new char[totalLength];

        span.CopyTo(result);
        suffix.CopyTo(result[span.Length..]);

        return new(result);
    }

    #endregion
}
