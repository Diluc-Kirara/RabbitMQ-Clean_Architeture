using Microsoft.Extensions.DependencyInjection;
using RabbitMQSongBuilder.Application.Services;

namespace RabbitMQSongBuilder.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ISongService, SongService>();

        return services;
    }
}
