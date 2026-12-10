using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Tests.Unit;

public sealed class SubscriptionStoreTests
{
    [Fact]
    public void AddStoresSubmittedTextAndAssignsAnId()
    {
        var store = new SubscriptionStore();

        Subscription subscription = store.Add("  https://example.com/feed.xml  ");

        Assert.Equal(1L, subscription.Id);
        Assert.Equal("  https://example.com/feed.xml  ", subscription.UrlText);
        Assert.Equal(new[] { subscription }, store.GetAll());
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\r\n")]
    public void AddRejectsEmptyOrWhitespaceOnlyText(string urlText)
    {
        var store = new SubscriptionStore();

        Assert.Throws<ArgumentException>(() => store.Add(urlText));
        Assert.Empty(store.GetAll());
    }

    [Fact]
    public void AddAllowsDuplicateText()
    {
        var store = new SubscriptionStore();

        Subscription first = store.Add("https://example.com/feed.xml");
        Subscription second = store.Add("https://example.com/feed.xml");

        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(new[] { first, second }, store.GetAll());
    }
}
