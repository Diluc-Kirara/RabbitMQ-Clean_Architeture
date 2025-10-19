using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using RabbitMQ.Client;
using RabbitMQAlbumBuilder.Application.Interfaces;
using RabbitMQAlbumBuilder.Domain.Entities;
using RabbitMQAlbumBuilder.Infrastructure.Persistence.Settings;

namespace RabbitMQAlbumBuilder.Infrastructure.Persistence.Repository;
public class AlbumRepository : IAlbumRepository
{
    private readonly List<Album> _storage = new();
    private readonly RabbitMqSettings _settings;

    public AlbumRepository(RabbitMqSettings settings)
    {
        _settings = settings;
    }

    public Task<Album> AddAsync(Album file)
    {
        _storage.Add(file);
        PublishToQueue("Add", file);
        return Task.FromResult(file);
    }

    private async Task PublishToQueue(string action, Album record)
    {
        var factory = new ConnectionFactory()
        {
            HostName = _settings.HostName,
            UserName = _settings.UserName,
            Password = _settings.Password
        };

        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: _settings.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var message = JsonSerializer.Serialize(record);
        var body = Encoding.UTF8.GetBytes(message);

        var basicProperties = new BasicProperties();
        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: _settings.QueueName,
            basicProperties: basicProperties,
            mandatory: false,
            body: body
        );
    }
}