using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialScale.Application.DTOs;
using SocialScale.Application.Services;

namespace SocialScale.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/feed")]
public class FeedController : ControllerBase
{
    private readonly FeedService _feedService;

    public FeedController(FeedService feedService)
    {
        _feedService = feedService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<PostDto>>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var feed = await _feedService.GetHomeFeedAsync(page, pageSize, cancellationToken);
        return Ok(feed);
    }
}
