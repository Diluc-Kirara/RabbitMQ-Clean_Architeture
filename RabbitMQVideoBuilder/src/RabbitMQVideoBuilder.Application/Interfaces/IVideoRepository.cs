using RabbitMQVideoBuilder.Application.DTO_s;
using RabbitMQVideoBuilder.Domain.Entities;

namespace RabbitMQVideoBuilder.Application.Interfaces;

public interface IVideoRepository
{
    Task<Video> AddAsync(Video file);
}
