using RabbitMQPlaylistBuilder.Application.DTO_s;
using RabbitMQPlaylistBuilder.Domain.Entities;

namespace RabbitMQPlaylistBuilder.Application.Services;

public interface IPlaylistService
{
    Task<Playlist> AddAsync(PlaylistDto dto);
}