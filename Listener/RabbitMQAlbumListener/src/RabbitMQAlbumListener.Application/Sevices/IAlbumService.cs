using RabbitMQAlbumListener.Domain.Entities;

namespace RabbitMQAlbumListener.Application.Sevices;

public interface IAlbumService
{
    Task CreateAsync(Album album);
}
