using Microsoft.EntityFrameworkCore;
using SocialScale.Application.Abstractions;
using SocialScale.Application.DTOs;
using SocialScale.Domain.Entities;

namespace SocialScale.Application.Services;

public class FollowService
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public FollowService(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task FollowAsync(string targetUserId, CancellationToken cancellationToken = default)
    {
        var currentId = RequireCurrentUserId();
        if (currentId == targetUserId)
        {
            throw new InvalidOperationException("You cannot follow yourself.");
        }

        var targetExists = await _db.Users.AnyAsync(u => u.Id == targetUserId, cancellationToken);
        if (!targetExists)
        {
            throw new KeyNotFoundException("User not found.");
        }

        var already = await _db.Follows.AnyAsync(
            f => f.FollowerId == currentId && f.FollowingId == targetUserId,
            cancellationToken);

        if (already)
        {
            return;
        }

        _db.Follows.Add(new Follow
        {
            FollowerId = currentId,
            FollowingId = targetUserId,
            CreatedAt = DateTime.UtcNow,
        });

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task UnfollowAsync(string targetUserId, CancellationToken cancellationToken = default)
    {
        var currentId = RequireCurrentUserId();
        var follow = await _db.Follows.FirstOrDefaultAsync(
            f => f.FollowerId == currentId && f.FollowingId == targetUserId,
            cancellationToken);

        if (follow is null)
        {
            return;
        }

        _db.Follows.Remove(follow);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserSummaryDto>> GetFollowersAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _db.Follows
            .Where(f => f.FollowingId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new UserSummaryDto(
                f.Follower.Id,
                f.Follower.UserName!,
                f.Follower.DisplayName,
                f.Follower.AvatarUrl))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserSummaryDto>> GetFollowingAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _db.Follows
            .Where(f => f.FollowerId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new UserSummaryDto(
                f.Following.Id,
                f.Following.UserName!,
                f.Following.DisplayName,
                f.Following.AvatarUrl))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserSummaryDto>> GetFriendsAsync(string userId, CancellationToken cancellationToken = default)
    {
        var followingIds = _db.Follows
            .Where(f => f.FollowerId == userId)
            .Select(f => f.FollowingId);

        return await _db.Follows
            .Where(f => f.FollowingId == userId && followingIds.Contains(f.FollowerId))
            .Select(f => new UserSummaryDto(
                f.Follower.Id,
                f.Follower.UserName!,
                f.Follower.DisplayName,
                f.Follower.AvatarUrl))
            .ToListAsync(cancellationToken);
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
