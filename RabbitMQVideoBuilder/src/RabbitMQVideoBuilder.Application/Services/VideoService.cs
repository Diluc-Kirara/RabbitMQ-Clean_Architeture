using RabbitMQVideoBuilder.Application.DTO_s;
using RabbitMQVideoBuilder.Application.Interfaces;
using RabbitMQVideoBuilder.Domain.Entities;

namespace RabbitMQVideoBuilder.Application.Services;

public class VideoService : IVideoService
{
    private readonly IVideoRepository _videoRepository;

    public VideoService(IVideoRepository videoRepository)
    {
        _videoRepository = videoRepository;
    }

    public async Task<Video> AddAsync(VideoDto dto)
    {
        var video = new Video
        {
            Title = dto.Title,
            Description = dto.Description,
            Duration = dto.Duration,
            UploadedBy = dto.UploadedBy,
            Category = dto.Category,
        };

        return await _videoRepository.AddAsync(video);
    }
}