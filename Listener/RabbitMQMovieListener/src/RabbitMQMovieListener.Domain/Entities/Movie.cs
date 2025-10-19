namespace RabbitMQMovieListener.Domain.Entities;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Director { get; set; }
    public string Genre { get; set; }
    public TimeSpan Duration { get; set; }
    public DateTime ReleasedAt { get; set; }
    public double Rating { get; set; }
    public string Description { get; set; }
    public string Language { get; set; }
    public decimal Budget { get; set; }
}
