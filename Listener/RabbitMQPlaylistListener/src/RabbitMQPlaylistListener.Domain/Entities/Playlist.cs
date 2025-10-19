namespace RabbitMQPlaylistListener.Domain.Entities;

public class Playlist
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int VideoCount { get; set; }
    public TimeSpan TotalDuration { get; set; }
    public bool IsPublic { get; set; }
    public string Thumbnail { get; set; }
}
