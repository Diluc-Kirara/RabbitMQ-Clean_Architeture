using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQSongListener.Application.Interfaces;
using RabbitMQSongListener.Infrastructure.Persistence;
using RabbitMQSongListener.Infrastructure.Persistence.Repositories;
using RabbitMQSongListener.Infrastructure.Persistence.Services;
using RabbitMQSongListener.Infrastructure.Persistence.Settings;

namespace RabbitMQSongListener.Infrastructure;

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

        services.AddScoped<ISongRepository, SongRepository>();
        services.AddHostedService<RabbitMqListenerService>();

        return services;
    }
}
