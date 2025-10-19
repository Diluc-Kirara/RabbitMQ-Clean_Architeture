using System.Globalization;
using RabbitMQMovieBuilder.Application.DTO_s;
using RabbitMQMovieBuilder.Application.Interfaces;
using RabbitMQMovieBuilder.Domain.Entities;

namespace RabbitMQMovieBuilder.Application.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movieRepository;

    public MovieService(IMovieRepository movieRepository)
    {
        _movieRepository = movieRepository;
    }

    public async Task<Movie> AddAsync(MovieDto dto)
    {
        var movie = new Movie
        {
            Title = dto.Title,
            Director = dto.Director,
            Genre = dto.Genre,
            Duration = dto.Duration,
            ReleasedAt = dto.ReleasedAt,
            Rating = dto.Rating,
            Description = dto.Description,
            Language = dto.Language,
            Budget = dto.Budget,
        };

        return await _movieRepository.AddAsync(movie);
    }
}