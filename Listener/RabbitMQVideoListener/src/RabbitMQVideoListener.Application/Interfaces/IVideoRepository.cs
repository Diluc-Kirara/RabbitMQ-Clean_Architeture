using RabbitMQVideoListener.Domain.Entities;

namespace RabbitMQVideoListener.Application.Interfaces;

public interface IVideoRepository
{
    Task AddAsync(Video video);
}