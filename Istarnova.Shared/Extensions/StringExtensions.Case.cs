#region "Header"

// File: StringExtensions.Case.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

namespace Istarnova.Extensions;

// The source generators compile this file too, so it has to do with netstandard2.1.
public static partial class StringExtensions
{
    #region "Constants"

    private const int MaxStackAlloc = 1024;

    #endregion

    #region "Methods"

    extension(string? text)
    {
        #region "Methods"

        /// <summary>
        ///     Alternates lower and upper case over the whole text, starting lower: "hello" becomes
        ///     "hElLo".
        /// </summary>
        /// <returns>Returns the alternated text, or an empty string when there is nothing to convert.</returns>
        public string ToAlternatingCase()
            => ConvertToAlternatingCase(text, true);

        /// <summary>
        ///     Joins the words of the text into one, each but the first starting with a capital:
        ///     "routine check-up" becomes "routineCheckUp". Anything that is not a letter or a digit
        ///     separates two words and does not survive.
        ///     A capital inside a word starts a new one, as in "ShelfSlot" or "HTTPServer".
        /// </summary>
        /// <returns>Returns the text in camelCase, or an empty string when there is nothing to convert.</returns>
        public string ToCamelCase()
            => ConvertToCamelCase(text, false);

        /// <summary>
        ///     Joins the words of the text with hyphens, all upper case: "routine check-up" becomes
        ///     "ROUTINE-CHECK-UP".
        ///     A capital inside a word starts a new one, as in "ShelfSlot" or "HTTPServer".
        /// </summary>
        /// <returns>Returns the text in COBOL-CASE, or an empty string when there is nothing to convert.</returns>
        public string ToCobolCase()
            => ConvertToDelimited(text, '-', true);

        /// <summary>
        ///     Joins the words of the text with underscores, all upper case: "routine check-up" becomes
        ///     "ROUTINE_CHECK_UP".
        ///     A capital inside a word starts a new one, as in "ShelfSlot" or "HTTPServer".
        /// </summary>
        /// <returns>Returns the text in CONSTANT_CASE, or an empty string when there is nothing to convert.</returns>
        public string ToConstantCase()
            => ConvertToDelimited(text, '_', true);

        /// <summary>
        ///     Joins the words of the text with hyphens, all lower case: "routine check-up" becomes
        ///     "routine-check-up".
        ///     A capital inside a word starts a new one, as in "ShelfSlot" or "HTTPServer".
        /// </summary>
        /// <returns>Returns the text in kebab-case, or an empty string when there is nothing to convert.</returns>
        public string ToKebabCase()
            => ConvertToDelimited(text, '-', false);

        /// <summary>
        ///     Joins the words of the text into one, each starting with a capital: "routine check-up"
        ///     becomes "RoutineCheckUp". Anything that is not a letter or a digit separates two words and
        ///     does not survive.
        ///     A capital inside a word starts a new one, as in "ShelfSlot" or "HTTPServer".
        /// </summary>
        /// <remarks>
        ///     Letters keep their alphabet: "Facharztüberweisung" stays as it is, umlauts and all. Where
        ///     the result has to be ASCII - an identifier, a column that stores one - transliterate
        ///     before converting.
        /// </remarks>
        /// <returns>Returns the text in PascalCase, or an empty string when there is nothing to convert.</returns>
        public string ToPascalCase()
            => ConvertToCamelCase(text, true);

        /// <summary>
        ///     Alternates upper and lower case over the whole text, starting upper: "hello" becomes
        ///     "HeLlO".
        /// </summary>
        /// <returns>Returns the alternated text, or an empty string when there is nothing to convert.</returns>
        public string ToReverseAlternatingCase()
            => ConvertToAlternatingCase(text, false);

        /// <summary>
        ///     Upper-cases the first letter of every sentence and lower-cases the rest, keeping the text
        ///     as text: "hello there. HOW are you?" becomes "Hello there. How are you?".
        /// </summary>
        /// <returns>Returns the text in sentence case, or an empty string when there is nothing to convert.</returns>
        public string ToSentenceCase()
            => ConvertToSentenceCase(text);

        /// <summary>
        ///     Joins the words of the text with underscores, all lower case: "routine check-up" becomes
        ///     "routine_check_up".
        ///     A capital inside a word starts a new one, as in "ShelfSlot" or "HTTPServer".
        /// </summary>
        /// <returns>Returns the text in snake_case, or an empty string when there is nothing to convert.</returns>
        public string ToSnakeCase()
            => ConvertToDelimited(text, '_', false);

        /// <summary>
        ///     Upper-cases the first letter of every word and lower-cases the rest, keeping the
        ///     separators: "the QUICK fox" becomes "The Quick Fox".
        /// </summary>
        /// <returns>Returns the text in title case, or an empty string when there is nothing to convert.</returns>
        public string ToTitleCase()
            => ConvertToTitleCase(text);

        /// <summary>
        ///     Joins the words of the text with hyphens, each starting on a capital: "routine check-up"
        ///     becomes "Routine-Check-Up".
        ///     A capital inside a word starts a new one, as in "ShelfSlot" or "HTTPServer".
        /// </summary>
        /// <returns>Returns the text in Train-Case, or an empty string when there is nothing to convert.</returns>
        public string ToTrainCase()
            => ConvertToTrainCase(text);

        #endregion
    }

    /// <summary>
    ///     Alternates upper and lower case over the whole text, separators counting as their own step -
    ///     which is what keeps the pattern going across a space instead of restarting on every word.
    /// </summary>
    /// <param name="text">The text to convert.</param>
    /// <param name="startLower">Whether the first character is lower case.</param>
    private static string ConvertToAlternatingCase(string? text, bool startLower)
    {
        if (text.IsEmpty())
        {
            return string.Empty;
        }

        return string.Create(text.Length, (text, startLower), static (destination, state) =>
        {
            var (source, lower) = state;

            for (var index = 0; index < source.Length; index++)
            {
                destination[index] = lower
                    ? char.ToLowerInvariant(source[index])
                    : char.ToUpperInvariant(source[index]);
                lower = !lower;
            }
        });
    }

    /// <summary>
    ///     Walks the text once and rebuilds it without its separators: every letter or digit is taken
    ///     over, everything else is dropped and marks the next letter as the start of a word.
    /// </summary>
    /// <param name="text">The text to convert.</param>
    /// <param name="upperFirst">Whether the first letter of the result is upper case.</param>
    private static string ConvertToCamelCase(string? text, bool upperFirst)
    {
        if (text.IsEmpty())
        {
            return string.Empty;
        }

        // Separators are dropped and nothing is ever added, so the result cannot be longer than the
        // input: one buffer of that size always holds it, and the string is built once, at the end.
        var buffer = text.Length <= MaxStackAlloc ? stackalloc char[text.Length] : new char[text.Length];

        return new(buffer[..WriteCamelCase(text, buffer, upperFirst)]);
    }

    /// <summary>
    ///     Walks the text once and puts a delimiter between its words: every letter or digit is taken
    ///     over in one case, and a run of anything else becomes a single delimiter - but only where a
    ///     word follows, so the result neither starts nor ends with one. A capital that starts a word
    ///     gets a delimiter too, see <see cref="StartsWord" />.
    /// </summary>
    /// <param name="text">The text to convert.</param>
    /// <param name="delimiter">The character that separates two words.</param>
    /// <param name="upperCase">Whether the letters are upper case.</param>
    private static string ConvertToDelimited(string? text, char delimiter, bool upperCase)
    {
        if (text.IsEmpty())
        {
            return string.Empty;
        }

        // At most one delimiter stands in front of every character.
        var maxLength = text.Length * 2;
        var buffer = maxLength <= MaxStackAlloc ? stackalloc char[maxLength] : new char[maxLength];

        return new(buffer[..WriteDelimited(text, buffer, delimiter, upperCase)]);
    }

    /// <summary>
    ///     Upper-cases the first letter of every sentence and lower-cases the rest. A sentence ends on
    ///     '.', '?', '!' or a line break; everything that is not a letter or a digit is kept as it is,
    ///     so the text stays readable rather than becoming one word.
    /// </summary>
    /// <param name="text">The text to convert.</param>
    private static string ConvertToSentenceCase(string? text)
    {
        if (text.IsEmpty())
        {
            return string.Empty;
        }

        // Every character is kept and only its case changes, so the length of the result is known up
        // front: it can be written straight into the string's own memory.
        return string.Create(text.Length, text, static (destination, source) =>
        {
            var newSentence = true;

            for (var index = 0; index < source.Length; index++)
            {
                var character = source[index];

                if (character is '.' or '?' or '!' or '\n')
                {
                    destination[index] = character;
                    newSentence = true;

                    continue;
                }

                if (!char.IsLetterOrDigit(character))
                {
                    destination[index] = character;

                    continue;
                }

                destination[index] = newSentence
                    ? char.ToUpperInvariant(character)
                    : char.ToLowerInvariant(character);
                newSentence = false;
            }
        });
    }

    /// <summary>
    ///     Upper-cases the first letter of every word and lower-cases the rest, keeping the separators:
    ///     "the QUICK fox" becomes "The Quick Fox".
    /// </summary>
    /// <remarks>
    ///     Deliberately not <c>TextInfo.ToTitleCase</c>, which leaves a word that is already all upper
    ///     case alone ("QUICK" stays "QUICK") and follows the culture's rules about small words.
    /// </remarks>
    /// <param name="text">The text to convert.</param>
    private static string ConvertToTitleCase(string? text)
    {
        if (text.IsEmpty())
        {
            return string.Empty;
        }

        return string.Create(text.Length, text, static (destination, source) =>
        {
            var startOfWord = true;

            for (var index = 0; index < source.Length; index++)
            {
                var character = source[index];

                if (!char.IsLetterOrDigit(character))
                {
                    destination[index] = character;
                    startOfWord = true;

                    continue;
                }

                destination[index] = startOfWord
                    ? char.ToUpperInvariant(character)
                    : char.ToLowerInvariant(character);
                startOfWord = false;
            }
        });
    }

    /// <summary>
    ///     Like <see cref="ConvertToDelimited" />, with every word starting on a capital: "Train-Case".
    /// </summary>
    /// <param name="text">The text to convert.</param>
    private static string ConvertToTrainCase(string? text)
    {
        if (text.IsEmpty())
        {
            return string.Empty;
        }

        var maxLength = text.Length * 2;
        var buffer = maxLength <= MaxStackAlloc ? stackalloc char[maxLength] : new char[maxLength];

        return new(buffer[..WriteTrainCase(text, buffer)]);
    }

    /// <summary>
    ///     Whether a word starts at this character without a separator in front of it: at the second "S" of "ShelfSlot" and at the
    ///     "S" of "HTTPServer". A capital after another one or after a digit only starts a word when a lower case letter follows:
    ///     "ROUTINE" and "3D" are one word each.
    /// </summary>
    private static bool StartsWord(ReadOnlySpan<char> text, int index)
        => index > 0 && char.IsUpper(text[index]) &&
           (char.IsLower(text[index - 1]) ||
            (char.IsLetterOrDigit(text[index - 1]) && index + 1 < text.Length && char.IsLower(text[index + 1])));

    private static int WriteCamelCase(ReadOnlySpan<char> text, Span<char> destination, bool upperFirst)
    {
        var written = 0;
        var startOfWord = upperFirst;
        var wordStarted = false;

        for (var index = 0; index < text.Length; index++)
        {
            var character = text[index];

            if (char.IsLetterOrDigit(character))
            {
                destination[written++] = startOfWord || StartsWord(text, index)
                    ? char.ToUpperInvariant(character)
                    : char.ToLowerInvariant(character);
                startOfWord = false;
                wordStarted = true;

                continue;
            }

            // A line is its own text: it starts the way the whole text started, so a converted list
            // reads the same on every line.
            if (character == '\n')
            {
                destination[written++] = character;
                startOfWord = upperFirst;
                wordStarted = false;

                continue;
            }

            // A separator in front of the first word does not make it the second one.
            startOfWord = upperFirst || wordStarted;
        }

        return written;
    }

    private static int WriteDelimited(ReadOnlySpan<char> text, Span<char> destination, char delimiter, bool upperCase)
    {
        var written = 0;
        var pendingDelimiter = false;
        var wordStarted = false;

        for (var index = 0; index < text.Length; index++)
        {
            var character = text[index];

            if (char.IsLetterOrDigit(character))
            {
                if (wordStarted && (pendingDelimiter || StartsWord(text, index)))
                {
                    destination[written++] = delimiter;
                }

                destination[written++] = upperCase
                    ? char.ToUpperInvariant(character)
                    : char.ToLowerInvariant(character);
                pendingDelimiter = false;
                wordStarted = true;

                continue;
            }

            if (character == '\n')
            {
                destination[written++] = character;
                pendingDelimiter = false;
                wordStarted = false;

                continue;
            }

            pendingDelimiter = true;
        }

        return written;
    }

    private static int WriteTrainCase(ReadOnlySpan<char> text, Span<char> destination)
    {
        var written = 0;
        var pendingDelimiter = false;
        var startOfWord = true;

        for (var index = 0; index < text.Length; index++)
        {
            var character = text[index];

            if (char.IsLetterOrDigit(character))
            {
                if (!startOfWord && (pendingDelimiter || StartsWord(text, index)))
                {
                    destination[written++] = '-';
                    startOfWord = true;
                }

                destination[written++] = startOfWord
                    ? char.ToUpperInvariant(character)
                    : char.ToLowerInvariant(character);
                pendingDelimiter = false;
                startOfWord = false;

                continue;
            }

            if (character == '\n')
            {
                destination[written++] = character;
                pendingDelimiter = false;
                startOfWord = true;

                continue;
            }

            pendingDelimiter = true;
        }

        return written;
    }

    #endregion
}
