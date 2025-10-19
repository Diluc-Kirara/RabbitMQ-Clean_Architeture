namespace RabbitMQVideoListener.Domain.Entities;

public class Video
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public TimeSpan Duration { get; set; }
    public DateTime UploadedAt { get; set; }
    public int UploadedBy { get; set; }
    public int Views { get; set; }
    public int Likes { get; set; }
    public int Dislikes { get; set; }
    public string Category { get; set; }
}
