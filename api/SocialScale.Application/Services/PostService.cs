using Microsoft.EntityFrameworkCore;
using SocialScale.Application.Abstractions;
using SocialScale.Application.DTOs;
using SocialScale.Domain.Entities;

namespace SocialScale.Application.Services;

public class PostService
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly IObjectStorage _objectStorage;

    public PostService(IAppDbContext db, ICurrentUser currentUser, IObjectStorage objectStorage)
    {
        _db = db;
        _currentUser = currentUser;
        _objectStorage = objectStorage;
    }

    public async Task<PostDto> CreateAsync(string caption, Stream imageStream, string contentType, string fileName, CancellationToken cancellationToken = default)
    {
        var authorId = RequireCurrentUserId();
        await _objectStorage.EnsureBucketAsync(cancellationToken);

        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = contentType switch
            {
                "image/png" => ".png",
                "image/webp" => ".webp",
                "image/gif" => ".gif",
                _ => ".jpg",
            };
        }

        var objectKey = $"posts/{authorId}/{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var imageUrl = await _objectStorage.UploadAsync(imageStream, objectKey, contentType, cancellationToken);

        var post = new Post
        {
            AuthorId = authorId,
            Caption = caption?.Trim() ?? string.Empty,
            ImageUrl = imageUrl,
            ImageObjectKey = objectKey,
            CreatedAt = DateTime.UtcNow,
        };

        _db.Posts.Add(post);
        await _db.SaveChangesAsync(cancellationToken);

        return (await GetByIdAsync(post.Id, cancellationToken))!;
    }

    public async Task<PostDto?> GetByIdAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        var currentId = _currentUser.UserId;
        var post = await _db.Posts
            .Include(p => p.Author)
            .Include(p => p.Likes)
            .FirstOrDefaultAsync(p => p.Id == postId, cancellationToken);

        return post is null ? null : Map(post, currentId);
    }

    public async Task<PagedResult<PostDto>> GetByUsernameAsync(string username, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);
        var currentId = _currentUser.UserId;

        var author = await _db.Users.FirstOrDefaultAsync(
            u => u.UserName == username.Trim().ToLowerInvariant(),
            cancellationToken);

        if (author is null)
        {
            throw new KeyNotFoundException("User not found.");
        }

        var query = _db.Posts
            .Include(p => p.Author)
            .Include(p => p.Likes)
            .Where(p => p.AuthorId == author.Id)
            .OrderByDescending(p => p.CreatedAt);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<PostDto>(items.Select(p => Map(p, currentId)).ToList(), page, pageSize, total);
    }

    public async Task LikeAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        var userId = RequireCurrentUserId();
        var exists = await _db.Posts.AnyAsync(p => p.Id == postId, cancellationToken);
        if (!exists)
        {
            throw new KeyNotFoundException("Post not found.");
        }

        var already = await _db.Likes.AnyAsync(l => l.PostId == postId && l.UserId == userId, cancellationToken);
        if (already)
        {
            return;
        }

        _db.Likes.Add(new Like
        {
            PostId = postId,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
        });

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task UnlikeAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        var userId = RequireCurrentUserId();
        var like = await _db.Likes.FirstOrDefaultAsync(l => l.PostId == postId && l.UserId == userId, cancellationToken);
        if (like is null)
        {
            return;
        }

        _db.Likes.Remove(like);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private static PostDto Map(Post post, string? currentUserId)
    {
        return new PostDto(
            post.Id,
            post.Caption,
            post.ImageUrl,
            post.CreatedAt,
            new UserSummaryDto(post.Author.Id, post.Author.UserName!, post.Author.DisplayName, post.Author.AvatarUrl),
            post.Likes.Count,
            currentUserId is not null && post.Likes.Any(l => l.UserId == currentUserId));
    }

    private string RequireCurrentUserId()
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            throw new UnauthorizedAccessException();
        }

        return _currentUser.UserId;
    }
}
