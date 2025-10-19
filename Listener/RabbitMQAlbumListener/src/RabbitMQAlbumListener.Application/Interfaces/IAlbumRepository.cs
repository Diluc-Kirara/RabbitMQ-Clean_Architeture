using RabbitMQAlbumListener.Domain.Entities;

namespace RabbitMQAlbumListener.Application.Interfaces;

public interface IAlbumRepository
{
    Task AddAsync(Album album);
}