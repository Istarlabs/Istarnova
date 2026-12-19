#region "Header"

// File: CrudViewModelBaseTests.cs
// Created 2026/12/19
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using Avalonia.Controls.Notifications;
using Istarnova.Avalonia.Dialogs;
using Istarnova.Avalonia.Notifications;
using Istarnova.Dialogs;
using Istarnova.Tests.BlazorFluentUI;
using Microsoft.EntityFrameworkCore;
using Moq;

#endregion

namespace Istarnova.Tests.AvaloniaEfCore.Crud;

/// <summary>
///     The CRUD flow against stand-ins for the dialogs and toasts, as an application's view model tests would run.
/// </summary>
public sealed class CrudViewModelBaseTests
{
    private readonly Mock<IDialogService> _dialogs = new();

    private readonly Mock<INotificationService> _notifications = new();

    private readonly BannerRepository _repository = new();

    private readonly BannerListViewModel _viewModel;

    public CrudViewModelBaseTests()
        => _viewModel = new(_repository, _dialogs.Object, _notifications.Object);

    [Fact]
    public async Task Create_ShouldOpenTheDialogOnANewRecord_CreateWhatItReturns_AndReload()
    {
        using var _ = new CultureScope("en");
        DialogOptions? options = null;
        _dialogs.Setup(dialogs => dialogs.ShowDialogAsync<BannerDialogView>(It.IsAny<object>(), It.IsAny<DialogOptions?>()))
            .Callback<object, DialogOptions?>((content, given) =>
            {
                options = given;
                ((Banner)content).Name = "Venti";
            })
            .ReturnsAsync((object content, DialogOptions? _) => DialogResult.Ok(content));

        await _viewModel.CreateCommand.ExecuteAsync(null);

        options!.Title.Should().Be("New entry: Banner");
        options.PrimaryAction.Should().Be("Add");
        _repository.Calls.Should().Equal("create Venti");
        Toasted(NotificationType.Success);
        _viewModel.List.Items.Should().HaveCount(2, "the list was loaded again");
    }

    [Fact]
    public async Task Edit_ShouldUpdate_WhenTheDialogViewModelClosesWithOkUpdate()
    {
        _dialogs.Setup(dialogs => dialogs.ShowDialogAsync<BannerDialogView>(It.IsAny<object>(), It.IsAny<DialogOptions?>()))
            .ReturnsAsync((object content, DialogOptions? _) =>
                DialogResult.Ok(FluentDialogResult<Banner>.OkUpdate((Banner)content)));

        await _viewModel.EditCommand.ExecuteAsync(new() { BannerId = 2 });

        _repository.Calls.Should().Equal("update Kaeya");
    }

    [Fact]
    public async Task Edit_ShouldSaySo_WhenTheRecordIsGone_OrTheDialogWasCancelled()
    {
        _dialogs.Setup(dialogs => dialogs.ShowDialogAsync<BannerDialogView>(It.IsAny<object>(), It.IsAny<DialogOptions?>()))
            .ReturnsAsync(DialogResult.Cancel);

        await _viewModel.EditCommand.ExecuteAsync(new() { BannerId = 99 });
        await _viewModel.EditCommand.ExecuteAsync(new() { BannerId = 1 });

        Toasted(NotificationType.Error);
        Toasted(NotificationType.Information);
        _repository.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task Save_ShouldShowTheConcurrencyText_WhenTheRecordChangedInTheMeantime()
    {
        using var _ = new CultureScope("en");
        _dialogs.Setup(dialogs => dialogs.ShowDialogAsync<BannerDialogView>(It.IsAny<object>(), It.IsAny<DialogOptions?>()))
            .ReturnsAsync((object content, DialogOptions? _) => DialogResult.Ok(content));
        _repository.Failure = new DbUpdateConcurrencyException();

        await _viewModel.EditCommand.ExecuteAsync(new() { BannerId = 1 });

        _notifications.Verify(notifications => notifications.Show(
            It.Is<string>(title => title.StartsWith("This record was changed elsewhere")),
            null,
            NotificationType.Error,
            null));
    }

    [Theory]
    [InlineData(false, "delete 2")]
    [InlineData(true)]
    public async Task Delete_ShouldDeleteByKey_OnlyWhenConfirmed(bool cancel, params string[] expected)
    {
        _dialogs.Setup(dialogs => dialogs.ShowConfirmationAsync(
                It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>()))
            .ReturnsAsync(cancel ? DialogResult.Cancel : DialogResult.Ok());

        await _viewModel.DeleteCommand.ExecuteAsync(new() { BannerId = 2 });

        _repository.Calls.Should().Equal(expected);
        Toasted(cancel ? NotificationType.Warning : NotificationType.Success);
    }

    private void Toasted(NotificationType type)
        => _notifications.Verify(notifications =>
            notifications.Show(It.IsAny<string>(), It.IsAny<string?>(), type, null), Times.AtLeastOnce);
}
