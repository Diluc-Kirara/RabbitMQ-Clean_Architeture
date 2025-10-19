using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQPlaylistListener.Application.Interfaces;
using RabbitMQPlaylistListener.Infrastructure.Persistence;
using RabbitMQPlaylistListener.Infrastructure.Persistence.Repositories;
using RabbitMQPlaylistListener.Infrastructure.Persistence.Services;
using RabbitMQPlaylistListener.Infrastructure.Persistence.Settings;

namespace RabbitMQPlaylistListener.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, string environmentName)
    {

        var rabbitSettings = new RabbitMqSettings();
        configuration.GetSection("RabbitMq").Bind(rabbitSettings);
        services.AddSingleton(rabbitSettings);

        if (environmentName != "Testing")
        {
            var connectionString = configuration.GetConnectionString("DatabaseConnection");

            services.AddDbContext<AppDbContext>(options =>
              options.UseSqlServer(connectionString));
        }

        services.AddScoped<IPlaylistRepository, PlaylistRepository>();
        services.AddHostedService<RabbitMqListenerService>();

        return services;
    }
}
