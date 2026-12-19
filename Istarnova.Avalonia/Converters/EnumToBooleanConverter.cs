#region "Header"

// File: EnumToBooleanConverter.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;

#endregion

namespace Istarnova.Avalonia.Converters;

/// <summary>
///     Binds a radio button to one value of an enum: true when the bound value equals the parameter, given as the value or
///     its name; checking the button sets that value.
/// </summary>
public sealed class EnumToBooleanConverter : IValueConverter
{
    #region "Properties"

    /// <summary>
    ///     The one instance, for <c>Converter="{x:Static ia:EnumToBooleanConverter.Instance}"</c>.
    /// </summary>
    public static EnumToBooleanConverter Instance { get; } = new();

    #endregion

    #region "Methods"

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is Enum && ParseParameter(value.GetType(), parameter) is { } expected
            ? expected.Equals(value)
            : BindingOperations.DoNothing;

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true && ParseParameter(Nullable.GetUnderlyingType(targetType) ?? targetType, parameter) is { } result
            ? result
            : BindingOperations.DoNothing;

    private static object? ParseParameter(Type enumType, object? parameter)
        => parameter switch
        {
            Enum value when value.GetType() == enumType => value,
            string name when enumType.IsEnum && Enum.TryParse(enumType, name, out var parsed) => parsed,
            _ => null
        };

    #endregion
}
