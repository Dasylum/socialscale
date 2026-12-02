using Microsoft.Extensions.DependencyInjection;
using SocialScale.Application.Services;

namespace SocialScale.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<UserService>();
        services.AddScoped<FollowService>();
        services.AddScoped<PostService>();
        services.AddScoped<FeedService>();
        return services;
    }
}
