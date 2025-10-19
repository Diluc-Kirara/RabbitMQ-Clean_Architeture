using RabbitMQPlaylistBuilder.Application.DTO_s;
using RabbitMQPlaylistBuilder.Domain.Entities;

namespace RabbitMQPlaylistBuilder.Application.Interfaces;

public interface IPlaylistRepository
{
    Task<Playlist> AddAsync(Playlist file);
}
