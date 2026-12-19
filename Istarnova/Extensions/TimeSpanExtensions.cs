#region "Header"

// File: TimeSpanExtensions.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Globalization;
using Istarnova.Resources;

#endregion

namespace Istarnova.Extensions;

public static class TimeSpanExtensions
{
    #region "Constants"

    /// <summary>
    ///     What <see cref="ToCompactString" /> shows from its <c>infiniteFrom</c> on.
    /// </summary>
    public const string Infinity = "∞";

    #endregion

    #region "Methods"

    extension(TimeSpan duration)
    {
        #region "Methods"

        /// <summary>
        ///     The duration with its two largest units, shortened, in the current language: <c>2d 4h</c>, <c>1h 2m</c>,
        ///     <c>5m 12s</c>. What a list column or a status bar shows for a remaining time or an uptime. A negative
        ///     duration counts as zero.
        /// </summary>
        /// <param name="infiniteFrom">
        ///     From this duration on, <see cref="Infinity" /> instead: a client that sends "never" as a large number
        ///     (qBittorrent's 100 days) says so here. None by default.
        /// </param>
        /// <param name="provider">The culture of the numbers; the current one when <see langword="null" />.</param>
        public string ToCompactString(TimeSpan? infiniteFrom = null, IFormatProvider? provider = null)
        {
            if (duration >= infiniteFrom)
            {
                return Infinity;
            }

            var time = duration < TimeSpan.Zero ? TimeSpan.Zero : duration;
            provider ??= CultureInfo.CurrentCulture;

            if (time.TotalDays >= 1.0)
            {
                return string.Format(provider, DateResources.DurationDaysHours, (int)time.TotalDays, time.Hours);
            }

            return time.TotalHours >= 1.0
                ? string.Format(provider, DateResources.DurationHoursMinutes, time.Hours, time.Minutes)
                : string.Format(provider, DateResources.DurationMinutesSeconds, time.Minutes, time.Seconds);
        }

        #endregion
    }

    #endregion
}
