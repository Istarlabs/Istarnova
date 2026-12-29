#region "Header"

// File: StringExtensions.Checks.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Diagnostics.CodeAnalysis;

#endregion

namespace Istarnova.Extensions;

// The source generators compile this file too, so it has to do with netstandard2.1.
public static partial class StringExtensions
{
    #region "Methods"

    extension([NotNullWhen(true)] string? text)
    {
        #region "Methods"

        /// <summary>
        ///     Whether the string holds at least one character. A <c>true</c> answer tells the compiler the string is not null.
        /// </summary>
        public bool NotEmpty()
            => !string.IsNullOrEmpty(text);

        /// <summary>
        ///     Whether the string holds at least one character that is not white space.
        /// </summary>
        public bool NotEmptyOrWhiteSpace()
            => !string.IsNullOrWhiteSpace(text);

        #endregion
    }

    extension([NotNullWhen(false)] string? text)
    {
        #region "Methods"

        /// <summary>
        ///     Whether the string is null or has no characters.
        /// </summary>
        public bool IsEmpty()
            => string.IsNullOrEmpty(text);

        /// <summary>
        ///     Whether the string is null, has no characters, or only white space.
        /// </summary>
        public bool IsEmptyOrWhiteSpace()
            => string.IsNullOrWhiteSpace(text);

        #endregion
    }

    /// <param name="str">The string to look at.</param>
    extension(string str)
    {
        #region "Methods"

        /// <summary>
        ///     Whether the string contains the value, compared ordinally. False when either of them is null or empty.
        /// </summary>
        /// <param name="value">The text to look for.</param>
        public bool ContainsOrdinal(string value)
            => str.NotEmpty() && value.NotEmpty()
                              && str.Contains(value, StringComparison.Ordinal);

        /// <summary>
        ///     Whether the string ends with the value, compared ordinally. False when either of them is null or empty.
        /// </summary>
        /// <param name="value">The text the string should end with.</param>
        public bool EndsWithOrdinal(string value)
            => str.NotEmpty() && value.NotEmpty()
                              && str.EndsWith(value, StringComparison.Ordinal);

        /// <summary>
        ///     Whether the string starts with the value, compared ordinally. False when either of them is null or empty.
        /// </summary>
        /// <param name="value">The text the string should start with.</param>
        public bool StartsWithOrdinal(string value)
            => str.NotEmpty() && value.NotEmpty()
                              && str.StartsWith(value, StringComparison.Ordinal);

        #endregion
    }

    #endregion
}
