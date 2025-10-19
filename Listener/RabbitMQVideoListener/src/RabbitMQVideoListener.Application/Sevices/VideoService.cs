using RabbitMQVideoListener.Application.Interfaces;
using RabbitMQVideoListener.Domain.Entities;

namespace RabbitMQVideoListener.Application.Sevices;

public class VideoService : IVideoService
{
    private readonly IVideoRepository _repository;

    public VideoService(IVideoRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateAsync(Video video)
    {
        await _repository.AddAsync(video);
    }
}
