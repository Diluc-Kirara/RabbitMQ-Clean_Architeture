using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RabbitMQMovieListener.Domain.Entities;

namespace RabbitMQMovieListener.Infrastructure.Persistence.Configurations;

public class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.ToTable("Movies");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.Director)
            .HasMaxLength(200);

        builder.Property(m => m.Genre)
            .HasMaxLength(100);

        builder.Property(m => m.Language)
            .HasMaxLength(50);

        builder.Property(m => m.Rating)
            .HasPrecision(3, 1);

        builder.Property(m => m.Budget)
            .HasPrecision(18, 2);
    }
}
