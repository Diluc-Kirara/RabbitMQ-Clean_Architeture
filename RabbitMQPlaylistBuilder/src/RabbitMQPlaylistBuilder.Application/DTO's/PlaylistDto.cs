namespace RabbitMQPlaylistBuilder.Application.DTO_s;

public class PlaylistDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int UserId { get; set; }
    public bool IsPublic { get; set; }
    public string Thumbnail { get; set; }
}
