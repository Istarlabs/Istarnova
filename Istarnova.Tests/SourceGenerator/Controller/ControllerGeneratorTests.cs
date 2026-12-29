#region "Header"

// File: ControllerGeneratorTests.cs
// Created 2026/12/29
// Developer: Pascal Klose
// SPDX-FileCopyrightText: 2026 The Istarnova Contributors
// SPDX-License-Identifier: GPL-3.0-or-later

#endregion

#region "Usings"

using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using Generated.Controllers;
using Generated.Dtos;
using Istarnova.Tests.AspNetCore;
using Istarnova.Tests.SourceGenerator.Controller.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.DependencyInjection;

#endregion

namespace Istarnova.Tests.SourceGenerator.Controller;

/// <summary>
///     Sends requests to the generated controllers. That they compile at all is part of what is tested here.
/// </summary>
public sealed class ControllerGeneratorTests : IAsyncLifetime
{
    #region "Fields"

    private readonly BookRepository _books = new();
    private readonly ShelfSlotRepository _slots = new();
    private WebApplication _app = null!;
    private HttpClient _client = null!;

    #endregion

    #region "Methods"

    public async ValueTask InitializeAsync()
    {
        var builder = TestHostApplication.CreateBuilder();
        builder.Services.AddControllers().AddApplicationPart(typeof(BookController).Assembly);
        builder.Services.AddSingleton<IBookRepository>(_books);
        builder.Services.AddSingleton<IShelfSlotRepository>(_slots);

        (_app, _client) = await TestHostApplication.StartAsync(builder, application => application.MapControllers().AllowAnonymous());
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _app.DisposeAsync();
    }

    [Fact]
    public void Controller_ShouldAskForASignedInUser_UnlessTheAttributeSaysOtherwise()
    {
        typeof(BookController).GetCustomAttribute<AuthorizeAttribute>().Should().NotBeNull();
        typeof(ShelfSlotController).GetCustomAttribute<AuthorizeAttribute>().Should().BeNull();
    }

    [Fact]
    public async Task Create_ShouldAnswerWithTheAddressOfTheEntity()
    {
        // Act
        var response = await _client.PostAsJsonAsync("api/books", new CreateBookDto { Title = "Emma", Isbn = "1" }, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location!.AbsolutePath.Should().Be("/api/books/1");
        (await ReadAsync<BookDto>("api/books/1")).Title.Should().Be("Emma");
    }

    [Fact]
    public async Task Create_ShouldAnswerBadRequest_WhenTheRepositoryRefuses()
    {
        // Arrange
        AddBooks("Emma");

        // Act
        var response = await _client.PostAsJsonAsync("api/books", new CreateBookDto { Title = "Emma", Isbn = "1" }, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        _books.Books.Should().ContainSingle();
    }

    [Fact]
    public async Task Create_ShouldAnswerBadRequest_WhenATextThatIsNotNullableIsMissing()
    {
        // Act
        var response = await _client.PostAsJsonAsync("api/books", new { Isbn = "1" }, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        _books.Books.Should().BeEmpty();
    }

    [Fact]
    public async Task Update_ShouldChangeTheEntityWithTheKey()
    {
        // Arrange
        AddBooks("Emma", "Persuasion");

        // Act
        var response = await _client.PutAsJsonAsync("api/books/2", new UpdateBookDto { Title = "Sanditon" }, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        _books.Books.Select(book => (book.BookId, book.Title)).Should().Equal((1, "Emma"), (2, "Sanditon"));
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task Endpoint_ShouldAnswerNotFound_WhenThereIsNoEntityWithTheKey(string method)
    {
        // Arrange
        using var request = new HttpRequestMessage(new(method), "api/books/7");
        request.Content = method == "PUT" ? JsonContent.Create(new UpdateBookDto { Title = "Emma" }) : null;

        // Act
        var response = await _client.SendAsync(request, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_ShouldRemoveTheEntityWithTheKey()
    {
        // Arrange
        AddBooks("Emma", "Persuasion");

        // Act
        var response = await _client.DeleteAsync("api/books/1", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        _books.Books.Should().ContainSingle().Which.Title.Should().Be("Persuasion");
    }

    [Fact]
    public async Task Queries_ShouldEachHaveARouteOfTheirOwn()
    {
        // Arrange
        AddBooks("Persuasion", "Emma");

        // Act & Assert
        (await ReadAsync<List<BookDto>>("api/books")).Select(book => book.Title).Should().Equal("Persuasion", "Emma");
        (await ReadAsync<List<BookDto>>("api/books/get-all-sorted")).Select(book => book.Title).Should().Equal("Emma", "Persuasion");
        (await ReadAsync<List<BookDto>>("api/books/by-title?title=mm")).Should().ContainSingle().Which.BookId.Should().Be(2);
        (await ReadAsync<List<string>>("api/books/titles")).Should().Equal("Persuasion", "Emma");
        (await ReadAsync<int>("api/books/count/by-title?title=Emma")).Should().Be(1);
        (await ReadAsync<int>("api/books/count-loaded")).Should().Be(2);
    }

    [Fact]
    public async Task Command_ShouldBePosted_WhenTheMethodReturnsNothing()
    {
        // Act
        var response = await _client.PostAsync("api/books/mark-as-read?id=1", null, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Endpoint_ShouldHandTheCancellationTokenOfTheRequestOn()
    {
        // Act
        await ReadAsync<List<BookDto>>("api/books");

        // Assert
        _books.LastCancellationToken.CanBeCanceled.Should().BeTrue();
    }

    [Fact]
    public async Task KeyOfTwoParts_ShouldBePartOfTheRoute()
    {
        // Act
        var created = await _client.PostAsJsonAsync("api/main/slots", new CreateShelfSlotDto { ShelfId = 3, Position = 4, Label = "old" }, TestContext.Current.CancellationToken);
        var updated = await _client.PutAsJsonAsync("api/main/slots/3/4", new UpdateShelfSlotDto { Label = "new" }, TestContext.Current.CancellationToken);
        var slot = await ReadAsync<ShelfSlotDto>("api/main/slots/3/4");
        var deleted = await _client.DeleteAsync("api/main/slots/3/4", TestContext.Current.CancellationToken);

        // Assert
        created.StatusCode.Should().Be(HttpStatusCode.Created);
        updated.StatusCode.Should().Be(HttpStatusCode.NoContent);
        slot.Should().Be(new ShelfSlotDto { ShelfId = 3, Position = 4, Label = "new" });
        deleted.StatusCode.Should().Be(HttpStatusCode.NoContent);
        _slots.Slots.Should().BeEmpty();
    }

    [Fact]
    public async Task Route_ShouldKeepItsBackslash()
    {
        // Act
        var response = await _client.GetAsync("api/not-a-word/slots", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData(nameof(IBookRepository.MergeAsync))]
    [InlineData(nameof(IBookRepository.QueryAsync))]
    [InlineData(nameof(IBookRepository.DeleteAsync))]
    public void Method_ShouldGetNoEndpoint_WhenARequestCannotSupplyWhatItNeeds(string methodName)
    {
        var actions = typeof(BookController).GetMethods().Where(method => method.GetCustomAttributes<HttpMethodAttribute>().Any());

        actions.Should().NotContain(method => method.Name == methodName.Replace("Async", string.Empty));
    }

    private void AddBooks(params string[] titles)
        => _books.Books.AddRange(titles.Select((title, index) => new Book { BookId = index + 1, Title = title }));

    private async Task<T> ReadAsync<T>(string address)
        => (await _client.GetFromJsonAsync<T>(address, TestContext.Current.CancellationToken))!;

    #endregion
}
