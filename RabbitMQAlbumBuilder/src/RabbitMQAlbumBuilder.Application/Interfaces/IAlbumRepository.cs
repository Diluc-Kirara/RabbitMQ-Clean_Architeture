using RabbitMQAlbumBuilder.Application.DTO_s;
using RabbitMQAlbumBuilder.Domain.Entities;

namespace RabbitMQAlbumBuilder.Application.Interfaces;

public interface IAlbumRepository
{
    Task<Album> AddAsync(Album file);
}
