namespace RabbitMQVideoBuilder.Application.DTO_s;

public class VideoDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public TimeSpan Duration { get; set; }
    public int UploadedBy { get; set; }
    public string Category { get; set; }
}
