using Microsoft.AspNetCore.Mvc.Testing;
using RSSFeedReader.UI.Models;
using RSSFeedReader.UI.Services;

namespace RSSFeedReader.UI.Tests.Integration;

public sealed class SubscriptionApiClientTests
{
    [Fact]
    public async Task ClientAddsAndLoadsSubscriptionsFromTheApi()
    {
        using var factory = new WebApplicationFactory<global::Program>();
        using HttpClient httpClient = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("http://localhost/api/")
        });
        var client = new SubscriptionApiClient(httpClient);

        SubscriptionDto added = await client.AddAsync("https://example.com/feed.xml");
        IReadOnlyList<SubscriptionDto> loaded = await client.GetAllAsync();

        Assert.Equal("https://example.com/feed.xml", added.UrlText);
        Assert.Single(loaded);
        Assert.Equal(added, loaded[0]);
    }
}
