using Microsoft.EntityFrameworkCore;
using SocialScale.Domain.Entities;

namespace SocialScale.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<AppUser> Users { get; }
    DbSet<Follow> Follows { get; }
    DbSet<Post> Posts { get; }
    DbSet<Like> Likes { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
