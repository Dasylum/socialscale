using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialScale.Application.DTOs;
using SocialScale.Application.Services;

namespace SocialScale.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;
    private readonly FollowService _followService;
    private readonly PostService _postService;

    public UsersController(UserService userService, FollowService followService, PostService postService)
    {
        _userService = userService;
        _followService = followService;
        _postService = postService;
    }

    [HttpGet("search")]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<UserSummaryDto>>> Search([FromQuery] string q, CancellationToken cancellationToken)
    {
        var results = await _userService.SearchAsync(q ?? string.Empty, cancellationToken: cancellationToken);
        return Ok(results);
    }

    [HttpGet("{username}")]
    [Authorize]
    public async Task<ActionResult<UserProfileDto>> GetByUsername(string username, CancellationToken cancellationToken)
    {
        var profile = await _userService.GetByUsernameAsync(username, cancellationToken);
        return profile is null ? NotFound(Problem(title: "User not found.", statusCode: 404)) : Ok(profile);
    }

    [HttpPut("me")]
    [Authorize]
    public async Task<ActionResult<UserProfileDto>> UpdateMe([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var profile = await _userService.UpdateProfileAsync(request, cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpPost("{userId}/follow")]
    [Authorize]
    public async Task<IActionResult> Follow(string userId, CancellationToken cancellationToken)
    {
        try
        {
            await _followService.FollowAsync(userId, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(Problem(title: ex.Message, statusCode: 404));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Problem(title: ex.Message, statusCode: 400));
        }
    }

    [HttpDelete("{userId}/follow")]
    [Authorize]
    public async Task<IActionResult> Unfollow(string userId, CancellationToken cancellationToken)
    {
        await _followService.UnfollowAsync(userId, cancellationToken);
        return NoContent();
    }

    [HttpGet("{userId}/followers")]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<UserSummaryDto>>> Followers(string userId, CancellationToken cancellationToken)
    {
        return Ok(await _followService.GetFollowersAsync(userId, cancellationToken));
    }

    [HttpGet("{userId}/following")]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<UserSummaryDto>>> Following(string userId, CancellationToken cancellationToken)
    {
        return Ok(await _followService.GetFollowingAsync(userId, cancellationToken));
    }

    [HttpGet("{userId}/friends")]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<UserSummaryDto>>> Friends(string userId, CancellationToken cancellationToken)
    {
        return Ok(await _followService.GetFriendsAsync(userId, cancellationToken));
    }

    [HttpGet("{username}/posts")]
    [Authorize]
    public async Task<ActionResult<PagedResult<PostDto>>> Posts(
        string username,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return Ok(await _postService.GetByUsernameAsync(username, page, pageSize, cancellationToken));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(Problem(title: ex.Message, statusCode: 404));
        }
    }
}
