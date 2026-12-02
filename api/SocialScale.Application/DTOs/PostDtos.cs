namespace SocialScale.Application.DTOs;

public record PostDto(
    Guid Id,
    string Caption,
    string ImageUrl,
    DateTime CreatedAt,
    UserSummaryDto Author,
    int LikeCount,
    bool LikedByMe);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
