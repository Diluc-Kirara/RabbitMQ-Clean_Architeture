using Microsoft.Extensions.DependencyInjection;
using RabbitMQVideoBuilder.Application.Services;

namespace RabbitMQVideoBuilder.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IVideoService, VideoService>();

        return services;
    }
}
