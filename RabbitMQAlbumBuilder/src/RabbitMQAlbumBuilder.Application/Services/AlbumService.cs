using RabbitMQAlbumBuilder.Application.DTO_s;
using RabbitMQAlbumBuilder.Application.Interfaces;
using RabbitMQAlbumBuilder.Domain.Entities;

namespace RabbitMQAlbumBuilder.Application.Services;

public class AlbumService : IAlbumService
{
    private readonly IAlbumRepository _albumRepository;

    public AlbumService(IAlbumRepository albumRepository)
    {
        _albumRepository = albumRepository;
    }

    public async Task<Album> AddAsync(AlbumDto dto)
    {
        var album = new Album
        {
            Title = dto.Title,
            Artist = dto.Artist,
            ReleasedAt = dto.ReleasedAt,
            Genre = dto.Genre,
            TotalTracks = dto.TotalTracks,
            Duration = dto.Duration,
            CoverImage = dto.CoverImage,
            Description = dto.Description,
        };

        return await _albumRepository.AddAsync(album);
    }
}