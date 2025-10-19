using RabbitMQVideoBuilder.Application.DTO_s;
using RabbitMQVideoBuilder.Application.Services;

namespace RabbitMQVideoBuilder.Api.Endpoints;

public static class VideoEndpoints
{
    public static void MapVideoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/files");

        group.MapPost("/", async (IVideoService service, VideoDto dto) =>
        {
            var result = await service.AddAsync(dto);
            return Results.Created($"/api/files/{result.Id}", result);
        });
    }
}
