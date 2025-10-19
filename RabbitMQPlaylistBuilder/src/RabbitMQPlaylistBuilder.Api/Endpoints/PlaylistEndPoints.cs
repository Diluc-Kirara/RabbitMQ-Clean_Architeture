using RabbitMQPlaylistBuilder.Application.DTO_s;
using RabbitMQPlaylistBuilder.Application.Services;

namespace RabbitMQPlaylistBuilder.Api.Endpoints;

public static class PlaylistEndpoints
{
    public static void MapPlaylistEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/files");

        group.MapPost("/", async (IPlaylistService service, PlaylistDto dto) =>
        {
            var result = await service.AddAsync(dto);
            return Results.Created($"/api/files/{result.Id}", result);
        });
    }
}
