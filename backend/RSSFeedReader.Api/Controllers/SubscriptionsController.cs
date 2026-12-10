using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Controllers;

[ApiController]
[Route("api/subscriptions")]
public sealed class SubscriptionsController(SubscriptionStore store) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<Subscription>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<Subscription>> Get()
    {
        return Ok(store.GetAll());
    }

    [HttpPost]
    [ProducesResponseType<Subscription>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Subscription> Add([FromBody] AddSubscriptionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UrlText))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "A subscription URL is required.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        Subscription subscription = store.Add(request.UrlText);
        return Created("/api/subscriptions", subscription);
    }
}
