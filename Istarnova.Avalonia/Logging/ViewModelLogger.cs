#region "Header"

// File: ViewModelLogger.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Microsoft.Extensions.Logging;

#endregion

namespace Istarnova.Avalonia.Logging;

/// <summary>
///     The log lines of the desktop building blocks, EventIds 6050–6079 (the Blazor ones end at 6049, applications start
///     at 6100).
/// </summary>
public static partial class ViewModelLogger
{
    #region "Methods"

    /// <summary>
    ///     A view model's operation failed; what the user saw is the message it showed, not the exception.
    /// </summary>
    [LoggerMessage(EventId = 6050, Level = LogLevel.Error, Message = "Unhandled failure in {viewModelName}")]
    public static partial void LogViewModelFailure(this ILogger logger, Exception exception, string viewModelName);

    /// <summary>
    ///     Settings could not be written; the application keeps running with what it has in memory.
    /// </summary>
    [LoggerMessage(EventId = 6051, Level = LogLevel.Warning, Message = "Could not save the layout of grid {gridKey}")]
    public static partial void LogGridLayoutNotSaved(this ILogger logger, Exception exception, string gridKey);

    /// <summary>
    ///     A repository list could not load; the grid shows the error instead of rows.
    /// </summary>
    [LoggerMessage(EventId = 6052, Level = LogLevel.Error, Message = "Could not load the list of {entityName}")]
    public static partial void LogListLoadFailed(this ILogger logger, Exception exception, string entityName);

    /// <summary>
    ///     A record follows neither the {TypeName}Id nor the Id convention, so it cannot be edited or deleted by key.
    /// </summary>
    [LoggerMessage(EventId = 6053, Level = LogLevel.Warning, Message = "The key of {entityName} could not be read")]
    public static partial void LogEntityKeyUnreadable(this ILogger logger, string entityName);

    #endregion
}
