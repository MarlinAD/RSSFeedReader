using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Tests.Integration;

public sealed class SubscriptionsApiTests
{
    [Fact]
    public async Task PostAddsSubscription()
    {
        using var factory = new WebApplicationFactory<Program>();
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response = await client.PostAsJsonAsync(
            "/api/subscriptions",
            new AddSubscriptionRequest("https://example.com/feed.xml"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Subscription? subscription = await response.Content.ReadFromJsonAsync<Subscription>();
        Assert.NotNull(subscription);
        Assert.Equal("https://example.com/feed.xml", subscription.UrlText);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task PostRejectsEmptyOrWhitespaceOnlyText(string urlText)
    {
        using var factory = new WebApplicationFactory<Program>();
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response = await client.PostAsJsonAsync(
            "/api/subscriptions",
            new AddSubscriptionRequest(urlText));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetReturnsEmptyListInitially()
    {
        using var factory = new WebApplicationFactory<Program>();
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync("/api/subscriptions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        List<Subscription>? subscriptions =
            await response.Content.ReadFromJsonAsync<List<Subscription>>();
        Assert.NotNull(subscriptions);
        Assert.Empty(subscriptions);
    }

    [Fact]
    public async Task GetReturnsAllSubscriptionsInTheCurrentSession()
    {
        using var factory = new WebApplicationFactory<Program>();
        using HttpClient client = factory.CreateClient();
        string[] urls =
        [
            "https://example.com/first.xml",
            "https://example.com/second.xml"
        ];

        foreach (string url in urls)
        {
            using HttpResponseMessage addResponse = await client.PostAsJsonAsync(
                "/api/subscriptions",
                new AddSubscriptionRequest(url));
            Assert.Equal(HttpStatusCode.Created, addResponse.StatusCode);
        }

        List<Subscription>? subscriptions =
            await client.GetFromJsonAsync<List<Subscription>>("/api/subscriptions");

        Assert.NotNull(subscriptions);
        Assert.Equal(urls, subscriptions.Select(subscription => subscription.UrlText));
    }
}
