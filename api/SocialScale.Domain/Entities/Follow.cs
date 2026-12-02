namespace SocialScale.Domain.Entities;

public class Follow
{
    public string FollowerId { get; set; } = string.Empty;
    public string FollowingId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public AppUser Follower { get; set; } = null!;
    public AppUser Following { get; set; } = null!;
}
