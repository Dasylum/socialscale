using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SocialScale.Application.Abstractions;
using SocialScale.Application.DTOs;
using SocialScale.Domain.Entities;

namespace SocialScale.Application.Services;

public class UserService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public UserService(UserManager<AppUser> userManager, IAppDbContext db, ICurrentUser currentUser)
    {
        _userManager = userManager;
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<UserProfileDto?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(
            u => u.UserName == username.Trim().ToLowerInvariant(),
            cancellationToken);

        return user is null ? null : await ToProfileAsync(user, cancellationToken);
    }

    public async Task<IReadOnlyList<UserSummaryDto>> SearchAsync(string query, int limit = 20, CancellationToken cancellationToken = default)
    {
        var q = query.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(q))
        {
            return Array.Empty<UserSummaryDto>();
        }

        return await _userManager.Users
            .Where(u => u.UserName!.Contains(q) || u.DisplayName.ToLower().Contains(q))
            .OrderBy(u => u.UserName)
            .Take(Math.Clamp(limit, 1, 50))
            .Select(u => new UserSummaryDto(u.Id, u.UserName!, u.DisplayName, u.AvatarUrl))
            .ToListAsync(cancellationToken);
    }

    public async Task<UserProfileDto?> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            throw new UnauthorizedAccessException();
        }

        var user = await _userManager.FindByIdAsync(_currentUser.UserId);
        if (user is null)
        {
            return null;
        }

        user.DisplayName = request.DisplayName.Trim();
        user.Bio = string.IsNullOrWhiteSpace(request.Bio) ? null : request.Bio.Trim();
        if (request.AvatarUrl is not null)
        {
            user.AvatarUrl = string.IsNullOrWhiteSpace(request.AvatarUrl) ? null : request.AvatarUrl.Trim();
        }

        await _userManager.UpdateAsync(user);
        return await ToProfileAsync(user, cancellationToken);
    }

    private async Task<UserProfileDto> ToProfileAsync(AppUser user, CancellationToken cancellationToken)
    {
        var followerCount = await _db.Follows.CountAsync(f => f.FollowingId == user.Id, cancellationToken);
        var followingCount = await _db.Follows.CountAsync(f => f.FollowerId == user.Id, cancellationToken);
        var postCount = await _db.Posts.CountAsync(p => p.AuthorId == user.Id, cancellationToken);

        var currentId = _currentUser.UserId;
        var isSelf = currentId == user.Id;
        var isFollowing = false;
        var isFriend = false;

        if (!isSelf && currentId is not null)
        {
            isFollowing = await _db.Follows.AnyAsync(
                f => f.FollowerId == currentId && f.FollowingId == user.Id,
                cancellationToken);
            isFriend = isFollowing && await _db.Follows.AnyAsync(
                f => f.FollowerId == user.Id && f.FollowingId == currentId,
                cancellationToken);
        }

        return new UserProfileDto(
            user.Id,
            user.UserName!,
            user.DisplayName,
            user.Bio,
            user.AvatarUrl,
            followerCount,
            followingCount,
            postCount,
            isFollowing,
            isFriend,
            isSelf);
    }
}
