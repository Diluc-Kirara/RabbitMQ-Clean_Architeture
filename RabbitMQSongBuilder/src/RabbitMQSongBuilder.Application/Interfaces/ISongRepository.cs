using RabbitMQSongBuilder.Application.DTO_s;
using RabbitMQSongBuilder.Domain.Entities;

namespace RabbitMQSongBuilder.Application.Interfaces;

public interface ISongRepository
{
    Task<Song> AddAsync(Song file);
}
