#region "Header"

// File: SaveBeforeCloseTests.cs
// Created 2026/12/22
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

using Bunit;
using Istarnova.Blazor.FluentUI;
using Istarnova.Blazor.FluentUI.Components;
using Istarnova.Blazor.FluentUI.Dialogs;
using Istarnova.Dialogs;
using Istarnova.EfCore.Repositories;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.FluentUI.AspNetCore.Components;

namespace Istarnova.Tests.BlazorFluentUI;

/// <summary>
///     A record is saved while its dialog is open: the dialog closes on success, and keeps the input otherwise.
/// </summary>
public class SaveBeforeCloseTests : BunitContext
{
    private const string AddFailed = "failed to add";
    private const string EditFailed = "failed to edit";

    private readonly CountryRepository _repository = new();

    public SaveBeforeCloseTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddIstarnovaFluentUI();
        Services.AddSingleton<IRepository<Country, int>>(_repository);
    }

    [Fact]
    public async Task Create_ShouldCloseTheDialog_WhenTheRecordWasSaved()
    {
        var (provider, page) = RenderPage();
        var opened = await OpenAsync(page, component => component.OpenAddNewDialogAsync());

        await SaveAsync(provider);
        await opened;

        provider.FindComponents<CountryDialog>().Should().BeEmpty();
        page.Instance.Refreshed.Should().Be(1);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Create_ShouldKeepTheDialogAndSayWhy_WhenTheRecordWasNotSaved(bool throws)
    {
        _repository.Create = () => throws ? throw new InvalidOperationException("unique index") : false;
        var (provider, page) = RenderPage();
        var opened = await OpenAsync(page, component => component.OpenAddNewDialogAsync());
        provider.FindComponent<CountryDialog>().Instance.Content.Name = "Typed";

        await SaveAsync(provider);

        opened.IsCompleted.Should().BeFalse();
        provider.FindComponent<CountryDialog>().Instance.Content.Name.Should().Be("Typed");
        provider.Markup.Should().Contain(AddFailed);
        page.Instance.Refreshed.Should().Be(0);
        page.Instance.Failures.Should().Be(1);

        _repository.Create = () => true;
        await SaveAsync(provider);
        await opened;

        provider.FindComponents<CountryDialog>().Should().BeEmpty();
        page.Instance.Refreshed.Should().Be(1);
    }

    [Fact]
    public async Task Update_ShouldKeepTheDialogAndSayWhy_WhenTheRecordIsGone()
    {
        _repository.Update = () => false;
        var (provider, page) = RenderPage();
        var opened = await OpenAsync(page, component => component.OpenUpdateDialogAsync(1));

        await SaveAsync(provider);

        opened.IsCompleted.Should().BeFalse();
        provider.Markup.Should().Contain(EditFailed);
        page.Instance.Refreshed.Should().Be(0);
    }

    [Fact]
    public async Task Create_ShouldUpdateOnTheNextAttempt_WhenOnlyTheFollowUpFailed()
    {
        var (provider, page) = RenderPage();
        page.Instance.FollowUp = () => throw new InvalidOperationException("contacts");
        var opened = await OpenAsync(page, component => component.OpenAddNewDialogAsync());

        await SaveAsync(provider);
        opened.IsCompleted.Should().BeFalse();

        page.Instance.FollowUp = () => Task.CompletedTask;
        await SaveAsync(provider);
        await opened;

        _repository.Calls.Should().Equal("create", "update");
    }

    [Fact]
    public async Task Create_ShouldStillReportTheRecord_WhenTheDialogWasDismissedWhileSaving()
    {
        var saving = new TaskCompletionSource<bool>();
        _repository.Pending = saving.Task;
        var (provider, page) = RenderPage();
        var opened = await OpenAsync(page, component => component.OpenAddNewDialogAsync());
        var dialog = provider.FindComponent<CountryDialog>().Instance.Dialog;

        var saved = SaveAsync(provider);
        await provider.InvokeAsync(dialog.CancelAsync);
        page.Instance.Refreshed.Should().Be(0);

        saving.SetResult(true);
        await saved;
        await opened;

        page.Instance.Refreshed.Should().Be(1);
    }

    [Fact]
    public async Task Create_ShouldSaveOnce_WhenTheDialogClosesTwiceWhileSaving()
    {
        var saving = new TaskCompletionSource<bool>();
        _repository.Pending = saving.Task;
        var (provider, page) = RenderPage();
        var opened = await OpenAsync(page, component => component.OpenAddNewDialogAsync());
        var dialog = provider.FindComponent<CountryDialog>().Instance;

        var first = provider.InvokeAsync(dialog.SaveAsync);
        await provider.InvokeAsync(dialog.SaveAsync);
        saving.SetResult(true);
        await first;
        await opened;

        _repository.Calls.Should().Equal("create");
    }

    [Fact]
    public async Task Create_ShouldStillSave_WhenTheApplicationUsesFluentUIsOwnDialogService()
    {
        Services.Replace(ServiceDescriptor.Scoped<IDialogService, DialogService>());
        var (provider, page) = RenderPage();
        var opened = await OpenAsync(page, component => component.OpenAddNewDialogAsync());

        await SaveAsync(provider);
        await opened;

        _repository.Calls.Should().Equal("create");
        page.Instance.Refreshed.Should().Be(1);
    }

    [Fact]
    public async Task Cancel_ShouldCloseTheDialogWithoutSaving()
    {
        var (provider, page) = RenderPage();
        var opened = await OpenAsync(page, component => component.OpenAddNewDialogAsync());

        await provider.InvokeAsync(provider.FindComponent<CountryDialog>().Instance.Dialog.CancelAsync);
        await opened;

        _repository.Calls.Should().BeEmpty();
        page.Instance.Refreshed.Should().Be(0);
    }

    [Fact]
    public async Task Delete_ShouldNotEndThePage_WhenTheRepositoryThrows()
    {
        _repository.Delete = () => throw new InvalidOperationException("still referenced");
        var (provider, page) = RenderPage();
        var asked = await OpenAsync(page, component => component.ConfirmDeleteAsync(1));

        await SaveAsync(provider);
        await asked;

        _repository.Calls.Should().Equal("delete");
        page.Instance.Refreshed.Should().Be(0);
    }

    private (IRenderedComponent<FluentDialogProvider> Provider, IRenderedComponent<CountryPage> Page) RenderPage()
        => (Render<FluentDialogProvider>(), Render<CountryPage>());

    /// <returns>The page's call, which runs until the dialog is closed.</returns>
    private static async Task<Task> OpenAsync(IRenderedComponent<CountryPage> page, Func<CountryPage, Task> open)
    {
        Task? opened = null;
        await page.InvokeAsync(() =>
        {
            opened = open(page.Instance);
        });

        return opened!;
    }

    private static Task SaveAsync(IRenderedComponent<FluentDialogProvider> provider)
    {
        var button = provider.FindComponents<FluentButton>().First(item => item.Instance.Appearance == ButtonAppearance.Primary);

        return provider.InvokeAsync(() => button.Instance.OnClick.InvokeAsync());
    }

    private sealed class Country
    {
        public int CountryId { get; set; }

        public string Name { get; set; } = string.Empty;
    }

    private sealed class CountryDialog : ComponentBase
    {
        [Parameter]
        public Country Content { get; set; } = null!;

        [CascadingParameter]
        public IDialogInstance Dialog { get; set; } = null!;

        public Task SaveAsync()
            => Dialog.CloseAsync(Content.CountryId > 0
                ? FluentDialogResult<Country>.OkUpdate(Content)
                : FluentDialogResult<Country>.OkCreate(Content));

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<FormDialogBody>(0);
            builder.AddComponentParameter(1, nameof(FormDialogBody.Model), Content);
            builder.AddComponentParameter(2, nameof(FormDialogBody.OnSave), EventCallback.Factory.Create(this, SaveAsync));
            builder.CloseComponent();
        }
    }

    private sealed class CountryPage : CrudComponentBase<CountryPage, Country, int, CountryDialog>
    {
        public int Failures { get; private set; }

        public Func<Task> FollowUp { get; set; } = () => Task.CompletedTask;

        public int Refreshed { get; private set; }

        protected override string EntityDisplayName => "Country";

        protected override void OnInitialized()
        {
            base.OnInitialized();
            DialogMessages.AddNewErrorMessage = AddFailed;
            DialogMessages.EditErrorMessage = EditFailed;
        }

        protected override string GetEntityName(Country entity) => entity.Name;

        protected override Task OnDialogActionCompletedAsync(FluentDialogResult<Country> result)
        {
            Refreshed++;

            return Task.CompletedTask;
        }

        protected override Task OnEntitySavedAsync(Country entity) => FollowUp();

        protected override Task OnEntitySaveFailedAsync(Country entity)
        {
            Failures++;

            return Task.CompletedTask;
        }

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
        }
    }

    private sealed class CountryRepository : IRepository<Country, int>
    {
        public List<string> Calls { get; } = [];

        public Func<bool> Create { get; set; } = () => true;

        public Func<bool> Delete { get; set; } = () => true;

        public Task<bool>? Pending { get; set; }

        public Func<bool> Update { get; set; } = () => true;

        public int Count => 1;

        public Country? this[int id] => new() { CountryId = id, Name = "Stored" };

        public Task<bool> CreateAsync(Country item, CancellationToken cancellationToken = default)
        {
            Calls.Add("create");

            return Pending ?? Task.FromResult(Create());
        }

        public Task<bool> DeleteAsync(Country item, CancellationToken cancellationToken = default) => Task.FromResult(true);

        public Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Calls.Add("delete");

            return Task.FromResult(Delete());
        }

        public Task<List<Country>> GetAllAsync(CancellationToken cancellationToken = default) => Task.FromResult<List<Country>>([]);

        public Task<Country?> GetAsync(int id, CancellationToken cancellationToken = default) => Task.FromResult(this[id]);

        public Task<bool> UpdateAsync(Country item, CancellationToken cancellationToken = default)
        {
            Calls.Add("update");

            return Task.FromResult(Update());
        }
    }
}
