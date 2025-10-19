using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using RabbitMQ.Client;
using RabbitMQSongBuilder.Application.Interfaces;
using RabbitMQSongBuilder.Domain.Entities;
using RabbitMQSongBuilder.Infrastructure.Persistence.Settings;

namespace RabbitMQSongBuilder.Infrastructure.Persistence.Repository;
public class SongRepository : ISongRepository
{
    private readonly List<Song> _storage = new();
    private readonly RabbitMqSettings _settings;

    public SongRepository(RabbitMqSettings settings)
    {
        _settings = settings;
    }

    public Task<Song> AddAsync(Song file)
    {
        _storage.Add(file);
        PublishToQueue("Add", file);
        return Task.FromResult(file);
    }

    private async Task PublishToQueue(string action, Song record)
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