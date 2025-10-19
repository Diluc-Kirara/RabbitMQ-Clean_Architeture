using RabbitMQAlbumListener.Application.Interfaces;
using RabbitMQAlbumListener.Domain.Entities;

namespace RabbitMQAlbumListener.Application.Sevices;

public class AlbumService : IAlbumService
{
    private readonly IAlbumRepository _repository;

    public AlbumService(IAlbumRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateAsync(Album album)
    {
        await _repository.AddAsync(album);
    }
}
