using RabbitMQPlaylistListener.Application.Interfaces;
using RabbitMQPlaylistListener.Domain.Entities;

namespace RabbitMQPlaylistListener.Application.Sevices;

public class PlaylistService : IPlaylistService
{
    private readonly IPlaylistRepository _repository;

    public PlaylistService(IPlaylistRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateAsync(Playlist playlist)
    {
        await _repository.AddAsync(playlist);
    }
}
