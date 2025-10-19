using RabbitMQVideoListener.Domain.Entities;

namespace RabbitMQVideoListener.Application.Sevices;

public interface IVideoService
{
    Task CreateAsync(Video video);
}
