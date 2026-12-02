namespace SocialScale.Application.DTOs;

public record UserSummaryDto(
    string Id,
    string Username,
    string DisplayName,
    string? AvatarUrl);

public record UserProfileDto(
    string Id,
    string Username,
    string DisplayName,
    string? Bio,
    string? AvatarUrl,
    int FollowerCount,
    int FollowingCount,
    int PostCount,
    bool IsFollowing,
    bool IsFriend,
    bool IsSelf);

public record UpdateProfileRequest(string DisplayName, string? Bio, string? AvatarUrl);
