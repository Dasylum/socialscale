using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialScale.Application.DTOs;
using SocialScale.Application.Services;

namespace SocialScale.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/posts")]
public class PostsController : ControllerBase
{
    private static readonly HashSet<string> AllowedImageTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/jpg",
        "image/png",
        "image/webp",
        "image/gif",
    };

    private readonly PostService _postService;

    public PostsController(PostService postService)
    {
        _postService = postService;
    }

    [HttpPost]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<ActionResult<PostDto>> Create([FromForm] string? caption, IFormFile image, CancellationToken cancellationToken)
    {
        if (image is null || image.Length == 0)
        {
            return BadRequest(Problem(title: "Image is required.", statusCode: 400));
        }

        if (!AllowedImageTypes.Contains(image.ContentType))
        {
            return BadRequest(Problem(title: "Unsupported image type.", statusCode: 400));
        }

        await using var stream = image.OpenReadStream();
        var post = await _postService.CreateAsync(caption ?? string.Empty, stream, image.ContentType, image.FileName, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { postId = post.Id }, post);
    }

    [HttpGet("{postId:guid}")]
    public async Task<ActionResult<PostDto>> GetById(Guid postId, CancellationToken cancellationToken)
    {
        var post = await _postService.GetByIdAsync(postId, cancellationToken);
        return post is null ? NotFound(Problem(title: "Post not found.", statusCode: 404)) : Ok(post);
    }

    [HttpPost("{postId:guid}/likes")]
    public async Task<IActionResult> Like(Guid postId, CancellationToken cancellationToken)
    {
        try
        {
            await _postService.LikeAsync(postId, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(Problem(title: ex.Message, statusCode: 404));
        }
    }

    [HttpDelete("{postId:guid}/likes")]
    public async Task<IActionResult> Unlike(Guid postId, CancellationToken cancellationToken)
    {
        await _postService.UnlikeAsync(postId, cancellationToken);
        return NoContent();
    }
}
