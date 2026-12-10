using System.Net.Http.Json;
using RSSFeedReader.UI.Models;

namespace RSSFeedReader.UI.Services;

public sealed class SubscriptionApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<SubscriptionDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        List<SubscriptionDto>? subscriptions =
            await httpClient.GetFromJsonAsync<List<SubscriptionDto>>(
                "subscriptions",
                cancellationToken);

        return subscriptions
            ?? throw new InvalidOperationException("The subscription API returned no response body.");
    }

    public async Task<SubscriptionDto> AddAsync(
        string urlText,
        CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync(
            "subscriptions",
            new AddSubscriptionRequest(urlText),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<SubscriptionDto>(
                cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("The subscription API returned no response body.");
    }
}
