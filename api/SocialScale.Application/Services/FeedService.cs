using Microsoft.EntityFrameworkCore;
using SocialScale.Application.Abstractions;
using SocialScale.Application.DTOs;

namespace SocialScale.Application.Services;

public class FeedService
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public FeedService(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<PostDto>> GetHomeFeedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            throw new UnauthorizedAccessException();
        }

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);
        var currentId = _currentUser.UserId;

        var authorIds = await _db.Follows
            .Where(f => f.FollowerId == currentId)
            .Select(f => f.FollowingId)
            .ToListAsync(cancellationToken);

        authorIds.Add(currentId);

        var query = _db.Posts
            .Include(p => p.Author)
            .Include(p => p.Likes)
            .Where(p => authorIds.Contains(p.AuthorId))
            .OrderByDescending(p => p.CreatedAt);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(post => new PostDto(
            post.Id,
            post.Caption,
            post.ImageUrl,
            post.CreatedAt,
            new UserSummaryDto(post.Author.Id, post.Author.UserName!, post.Author.DisplayName, post.Author.AvatarUrl),
            post.Likes.Count,
            post.Likes.Any(l => l.UserId == currentId))).ToList();

        return new PagedResult<PostDto>(dtos, page, pageSize, total);
    }
}
