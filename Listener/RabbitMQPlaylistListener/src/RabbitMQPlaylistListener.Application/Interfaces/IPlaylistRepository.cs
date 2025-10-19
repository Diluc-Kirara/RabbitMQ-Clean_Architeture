using RabbitMQPlaylistListener.Domain.Entities;

namespace RabbitMQPlaylistListener.Application.Interfaces;

public interface IPlaylistRepository
{
    Task AddAsync(Playlist playlist);
}