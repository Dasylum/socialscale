using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SocialScale.Application.Abstractions;
using SocialScale.Application.DTOs;
using SocialScale.Domain.Entities;

namespace SocialScale.Application.Services;

public class AuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ITokenService _tokenService;

    public AuthService(UserManager<AppUser> userManager, ITokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _userManager.Users.AnyAsync(u => u.UserName == username, cancellationToken))
        {
            throw new InvalidOperationException("Username is already taken.");
        }

        if (await _userManager.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        var user = new AppUser
        {
            UserName = username,
            Email = email,
            DisplayName = string.IsNullOrWhiteSpace(request.DisplayName) ? username : request.DisplayName.Trim(),
            CreatedAt = DateTime.UtcNow,
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        return CreateAuthResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var key = request.EmailOrUsername.Trim().ToLowerInvariant();
        var user = await _userManager.Users.FirstOrDefaultAsync(
            u => u.Email == key || u.UserName == key,
            cancellationToken);

        if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        return CreateAuthResponse(user);
    }

    private AuthResponse CreateAuthResponse(AppUser user)
    {
        var (token, expiresAt) = _tokenService.CreateAccessToken(user);
        return new AuthResponse(
            token,
            expiresAt,
            new UserSummaryDto(user.Id, user.UserName!, user.DisplayName, user.AvatarUrl));
    }
}
