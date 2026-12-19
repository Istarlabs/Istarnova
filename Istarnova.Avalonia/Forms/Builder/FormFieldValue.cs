#region "Header"

// File: FormFieldValue.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using CommunityToolkit.Mvvm.ComponentModel;
using Istarnova.Extensions;

#endregion

namespace Istarnova.Avalonia.Forms.Builder;

/// <summary>
///     The view model of one generated field: the value as loaded from a JSON object, the value as edited, and whether it
///     changed. Numbers are shown in the definition's unit and stored in the object's.
/// </summary>
public sealed partial class FormFieldValue : ObservableObject
{
    #region "Fields"

    private FormChoice? _initialChoice;

    private decimal? _initialNumber;

    private string _initialText = string.Empty;

    private bool _initialToggle;

    #endregion

    #region "Constructor"

    /// <summary>
    ///     Loads the value of <paramref name="definition" /> from <paramref name="values" />.
    /// </summary>
    /// <param name="definition">What is edited.</param>
    /// <param name="values">
    ///     The stored values; a key it lacks makes the field unavailable (an older server without that setting), except a
    ///     password, which is never part of it.
    /// </param>
    public FormFieldValue(FormFieldDefinition definition, JsonObject values)
    {
        Definition = definition;
        IsAvailable = definition.Kind == FormFieldKind.Password || values.ContainsKey(definition.Key);

        if (IsAvailable)
        {
            Load(values[definition.Key]);
        }
    }

    #endregion

    #region "Properties"

    /// <summary>
    ///     The chosen value of a choice.
    /// </summary>
    [ObservableProperty]
    public partial FormChoice? Choice { get; set; }

    /// <summary>
    ///     What is edited.
    /// </summary>
    public FormFieldDefinition Definition { get; }

    /// <summary>
    ///     Whether the stored values have this field at all.
    /// </summary>
    public bool IsAvailable { get; }

    /// <summary>
    ///     Whether the value differs from the one loaded; a password counts as changed once something is typed.
    /// </summary>
    public bool IsChanged
        => IsAvailable && Definition.Kind switch
        {
            FormFieldKind.Toggle => Toggle != _initialToggle,
            FormFieldKind.Number or FormFieldKind.Decimal => Number is not null && Number != _initialNumber,
            FormFieldKind.Password => Text.NotEmpty(),
            FormFieldKind.Choice => Choice is not null && Choice != _initialChoice,
            _ => Text != _initialText
        };

    /// <summary>
    ///     The number, in the shown unit.
    /// </summary>
    [ObservableProperty]
    public partial decimal? Number { get; set; }

    /// <summary>
    ///     The text; for a password, empty means "keep the stored one".
    /// </summary>
    [ObservableProperty]
    public partial string Text { get; set; } = string.Empty;

    /// <summary>
    ///     The yes or no of a toggle.
    /// </summary>
    [ObservableProperty]
    public partial bool Toggle { get; set; }

    #endregion

    #region "Methods"

    /// <summary>
    ///     The value to store, in the stored unit and type.
    /// </summary>
    public JsonNode? ToJson()
        => Definition.Kind switch
        {
            FormFieldKind.Toggle => JsonValue.Create(Toggle),
            FormFieldKind.Number => JsonValue.Create((long)Math.Round(Number ?? 0m) * Definition.Scale),
            FormFieldKind.Decimal => JsonValue.Create((double)((Number ?? 0m) * Definition.Scale)),
            FormFieldKind.Choice when Definition.NumericChoice && Choice is not null =>
                JsonValue.Create(long.Parse(Choice.Value, CultureInfo.InvariantCulture)),
            FormFieldKind.Choice => JsonValue.Create(Choice?.Value),
            _ => JsonValue.Create(Text)
        };

    private void Load(JsonNode? value)
    {
        switch (Definition.Kind)
        {
            case FormFieldKind.Toggle:
                Toggle = _initialToggle = value?.GetValueKind() == JsonValueKind.True;

                break;
            case FormFieldKind.Number:
            case FormFieldKind.Decimal:
                Number = _initialNumber = value?.GetValueKind() == JsonValueKind.Number
                    ? Math.Round(
                        decimal.Parse(value.ToJsonString(), NumberStyles.Float, CultureInfo.InvariantCulture) / Definition.Scale,
                        Definition.Kind == FormFieldKind.Decimal ? 2 : 0)
                    : null;

                break;
            case FormFieldKind.Choice:
                var stored = value?.GetValueKind() switch
                {
                    JsonValueKind.Number => value.ToJsonString(),
                    JsonValueKind.String => value.GetValue<string>(),
                    _ => null
                };
                Choice = _initialChoice = Definition.Choices?.FirstOrDefault(choice => choice.Value == stored);

                break;
            case FormFieldKind.Password:
                break;
            default:
                Text = _initialText = value?.GetValueKind() == JsonValueKind.String
                    ? value.GetValue<string>()
                    : string.Empty;

                break;
        }
    }

    #endregion
}
