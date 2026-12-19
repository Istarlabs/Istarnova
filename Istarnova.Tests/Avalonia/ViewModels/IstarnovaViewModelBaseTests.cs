#region "Header"

// File: IstarnovaViewModelBaseTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls.Notifications;
using Istarnova.Avalonia.Dialogs;
using Istarnova.Avalonia.Notifications;
using Moq;

#endregion

namespace Istarnova.Tests.Avalonia.ViewModels;

/// <summary>
///     The base against stand-ins for the services, as an application's view model tests would run.
/// </summary>
public sealed class IstarnovaViewModelBaseTests
{
    private readonly Mock<IDialogService> _dialogs = new();

    private readonly Mock<INotificationService> _notifications = new();

    [Fact]
    public async Task ConfirmDelete_ShouldDeleteAndReload_OnlyWhenConfirmed()
    {
        var deleted = 0;
        var reloaded = 0;
        var viewModel = new TestViewModel(_dialogs.Object, _notifications.Object);
        Answer(DialogResult.Cancel);

        await viewModel.ConfirmDelete(Delete(true), Reload);
        deleted.Should().Be(0);

        Answer(DialogResult.Ok());
        await viewModel.ConfirmDelete(Delete(true), Reload);
        deleted.Should().Be(1);
        reloaded.Should().Be(1);
        _dialogs.Verify(dialogs => dialogs.ShowConfirmationAsync("Delete it?", "Delete", It.IsAny<string?>(), "Delete", null));

        Func<Task<bool>> Delete(bool result)
            => () =>
            {
                deleted++;

                return Task.FromResult(result);
            };

        Task Reload()
        {
            reloaded++;

            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task ConfirmDelete_ShouldToastTheFailure_WhenTheDeleteFailsOrThrows()
    {
        var viewModel = new TestViewModel(_dialogs.Object, _notifications.Object);
        Answer(DialogResult.Ok());

        await viewModel.ConfirmDelete(() => Task.FromResult(false), () => Task.CompletedTask);
        await viewModel.ConfirmDelete(() => throw new IOException("gone"), () => Task.CompletedTask);

        _notifications.Verify(
            notifications => notifications.Show("Could not delete", null, NotificationType.Error, null),
            Times.Exactly(2));
    }

    [Fact]
    public void LogAndDescribeError_ShouldPreferTheApplicationsText()
    {
        var viewModel = new TestViewModel(_dialogs.Object, _notifications.Object);

        viewModel.Describe(new TimeoutException()).Should().Be("The server did not answer");
        viewModel.Describe(new IOException()).Should().Be("Something went wrong");
    }

    private void Answer(DialogResult result)
        => _dialogs
            .Setup(dialogs => dialogs.ShowConfirmationAsync(
                It.IsAny<string>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<string?>()))
            .ReturnsAsync(result);
}
