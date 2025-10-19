using RabbitMQVideoBuilder.Application.DTO_s;
using RabbitMQVideoBuilder.Domain.Entities;

namespace RabbitMQVideoBuilder.Application.Services;

public interface IVideoService
{
    Task<Video> AddAsync(VideoDto dto);
}