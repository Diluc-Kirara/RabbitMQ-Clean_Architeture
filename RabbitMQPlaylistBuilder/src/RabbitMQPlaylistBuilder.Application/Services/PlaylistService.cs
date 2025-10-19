using RabbitMQPlaylistBuilder.Application.DTO_s;
using RabbitMQPlaylistBuilder.Application.Interfaces;
using RabbitMQPlaylistBuilder.Domain.Entities;

namespace RabbitMQPlaylistBuilder.Application.Services;

public class PlaylistService : IPlaylistService
{
    private readonly IPlaylistRepository _playlistRepository;

    public PlaylistService(IPlaylistRepository playlistRepository)
    {
        _playlistRepository = playlistRepository;
    }

    public async Task<Playlist> AddAsync(PlaylistDto dto)
    {
        var playlist = new Playlist
        {
            Title = dto.Title,
            Description = dto.Description,
            UserId = dto.UserId,
            IsPublic = dto.IsPublic,
            Thumbnail = dto.Thumbnail,
        };

        return await _playlistRepository.AddAsync(playlist);
    }
}