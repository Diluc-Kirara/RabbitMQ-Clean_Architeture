using Microsoft.Extensions.DependencyInjection;
using RabbitMQAlbumBuilder.Application.Services;

namespace RabbitMQAlbumBuilder.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAlbumService, AlbumService>();

        return services;
    }
}
