using Microsoft.Extensions.DependencyInjection;
using RabbitMQPlaylistBuilder.Application.Services;

namespace RabbitMQPlaylistBuilder.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPlaylistService, PlaylistService>();

        return services;
    }
}
