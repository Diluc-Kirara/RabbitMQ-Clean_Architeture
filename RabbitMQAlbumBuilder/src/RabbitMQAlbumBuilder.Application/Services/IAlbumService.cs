using RabbitMQAlbumBuilder.Application.DTO_s;
using RabbitMQAlbumBuilder.Domain.Entities;

namespace RabbitMQAlbumBuilder.Application.Services;

public interface IAlbumService
{
    Task<Album> AddAsync(AlbumDto dto);
}