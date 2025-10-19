using RabbitMQSongBuilder.Application.DTO_s;
using RabbitMQSongBuilder.Application.Services;

namespace RabbitMQSongBuilder.Api.Endpoints;

public static class SongEndpoints
{
    public static void MapSongEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/files");

        group.MapPost("/", async (ISongService service, SongDto dto) =>
        {
            var result = await service.AddAsync(dto);
            return Results.Created($"/api/files/{result.Id}", result);
        });
    }
}
