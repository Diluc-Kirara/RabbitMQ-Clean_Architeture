using RabbitMQSongBuilder.Application.DTO_s;
using RabbitMQSongBuilder.Application.Interfaces;
using RabbitMQSongBuilder.Domain.Entities;

namespace RabbitMQSongBuilder.Application.Services;

public class SongService : ISongService
{
    private readonly ISongRepository _songRepository;

    public SongService(ISongRepository songRepository)
    {
        _songRepository = songRepository;
    }

    public async Task<Song> AddAsync(SongDto dto)
    {
        var song = new Song
        {
            Title = dto.Title,
            Artist = dto.Artist,
            Album = dto.Album,
            Genre = dto.Genre,
            Duration = dto.Duration,
            ReleasedAt = dto.ReleasedAt,
            FilePath = dto.FilePath,
        };

        return await _songRepository.AddAsync(song);
    }
}