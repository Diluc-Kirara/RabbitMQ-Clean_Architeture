using RabbitMQSongBuilder.Application.DTO_s;
using RabbitMQSongBuilder.Domain.Entities;

namespace RabbitMQSongBuilder.Application.Services;

public interface ISongService
{
    Task<Song> AddAsync(SongDto dto);
}