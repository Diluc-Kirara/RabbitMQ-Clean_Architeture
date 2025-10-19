using RabbitMQAlbumBuilder.Application.DTO_s;
using RabbitMQAlbumBuilder.Application.Services;

namespace RabbitMQAlbumBuilder.Api.Endpoints;

public static class AlbumEndpoints
{
    public static void MapAlbumEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/files");

        group.MapPost("/", async (IAlbumService service, AlbumDto dto) =>
        {
            var result = await service.AddAsync(dto);
            return Results.Created($"/api/files/{result.Id}", result);
        });
    }
}
