using RabbitMQSongListener.Application.Interfaces;
using RabbitMQSongListener.Domain.Entities;

namespace RabbitMQSongListener.Application.Sevices;

public class SongService : ISongService
{
    private readonly ISongRepository _repository;

    public SongService(ISongRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateAsync(Song song)
    {
        await _repository.AddAsync(song);
    }
}
