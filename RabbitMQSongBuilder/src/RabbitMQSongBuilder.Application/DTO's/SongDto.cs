namespace RabbitMQSongBuilder.Application.DTO_s;

public class SongDto
{
    public string Title { get; set; }
    public string Artist { get; set; }
    public string Album { get; set; }
    public string Genre { get; set; }
    public TimeSpan Duration { get; set; }
    public DateTime ReleasedAt { get; set; }
    public string FilePath { get; set; }
}
