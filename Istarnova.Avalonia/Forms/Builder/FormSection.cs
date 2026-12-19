#region "Header"

// File: FormSection.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Text.Json.Nodes;

#endregion

namespace Istarnova.Avalonia.Forms.Builder;

/// <summary>
///     A section with its loaded fields, as a <see cref="FormBuilderView" /> shows it.
/// </summary>
/// <param name="Title">The tab's title.</param>
/// <param name="Fields">The fields the stored values have.</param>
/// <param name="Hint">A line over the fields.</param>
public sealed record FormSection(string Title, IReadOnlyList<FormFieldValue> Fields, string? Hint = null)
{
    #region "Methods"

    /// <summary>
    ///     Loads the fields of <paramref name="definitions" /> from <paramref name="values" />; a field the values lack is
    ///     left out, and a section left without fields as well.
    /// </summary>
    public static IReadOnlyList<FormSection> Build(IEnumerable<FormSectionDefinition> definitions, JsonObject values)
        =>
        [
            .. definitions
                .Select(section => new FormSection(
                    section.Title,
                    [.. section.Fields.Select(field => new FormFieldValue(field, values)).Where(field => field.IsAvailable)],
                    section.Hint))
                .Where(section => section.Fields.Count > 0)
        ];

    /// <summary>
    ///     The changed values only, to store or send; empty when nothing changed.
    /// </summary>
    public static JsonObject Changes(IEnumerable<FormSection> sections)
    {
        var changes = new JsonObject();

        foreach (var field in sections.SelectMany(section => section.Fields).Where(field => field.IsChanged))
        {
            changes[field.Definition.Key] = field.ToJson();
        }

        return changes;
    }

    #endregion
}
