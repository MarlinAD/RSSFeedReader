using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class SubscriptionStore
{
    private readonly object _sync = new();
    private readonly List<Subscription> _subscriptions = [];
    private long _nextId = 1;

    public Subscription Add(string urlText)
    {
        if (string.IsNullOrWhiteSpace(urlText))
        {
            throw new ArgumentException("A subscription URL is required.", nameof(urlText));
        }

        lock (_sync)
        {
            var subscription = new Subscription(_nextId++, urlText);
            _subscriptions.Add(subscription);
            return subscription;
        }
    }

    public IReadOnlyList<Subscription> GetAll()
    {
        lock (_sync)
        {
            return _subscriptions.ToArray();
        }
    }
}
