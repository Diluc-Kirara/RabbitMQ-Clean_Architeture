using RabbitMQPlaylistListener.Domain.Entities;

namespace RabbitMQPlaylistListener.Application.Sevices;

public interface IPlaylistService
{
    Task CreateAsync(Playlist playlist);
}
