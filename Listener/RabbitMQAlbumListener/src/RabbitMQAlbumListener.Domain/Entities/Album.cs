namespace RabbitMQAlbumListener.Domain.Entities;

public class Album
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Artist { get; set; }
    public DateTime ReleasedAt { get; set; }
    public string Genre { get; set; }
    public int TotalTracks { get; set; }
    public TimeSpan Duration { get; set; }
    public string CoverImage { get; set; }
    public string Label { get; set; }
    public string Description { get; set; }
}
