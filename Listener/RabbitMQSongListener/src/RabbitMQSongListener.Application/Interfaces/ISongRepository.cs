using RabbitMQSongListener.Domain.Entities;

namespace RabbitMQSongListener.Application.Interfaces;

public interface ISongRepository
{
    Task AddAsync(Song song);
}