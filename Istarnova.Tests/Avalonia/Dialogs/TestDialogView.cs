#region "Header"

// File: TestDialogView.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls;

#endregion

namespace Istarnova.Tests.Avalonia.Dialogs;

/// <summary>
///     A dialog's view, as an application writes one in XAML.
/// </summary>
public sealed class TestDialogView : UserControl
{
    #region "Constructor"

    public TestDialogView()
        => Content = new TextBlock { Text = "Body" };

    #endregion
}
