using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RabbitMQVideoListener.Application.Interfaces;
using RabbitMQVideoListener.Domain.Entities;

namespace RabbitMQVideoListener.Infrastructure.Persistence.Repositories;

public class VideoRepository : IVideoRepository
{
    private readonly AppDbContext _context;

    public VideoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Video video)
    {
        _context.Videos.Add(video);
        await _context.SaveChangesAsync();
    }

}
