using RabbitMQSongListener.Domain.Entities;

namespace RabbitMQSongListener.Application.Sevices;

public interface ISongService
{
    Task CreateAsync(Song song);
}
