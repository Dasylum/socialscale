using SocialScale.Domain.Entities;

namespace SocialScale.Application.Abstractions;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateAccessToken(AppUser user);
}
