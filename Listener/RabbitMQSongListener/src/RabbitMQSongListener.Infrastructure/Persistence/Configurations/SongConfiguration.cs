using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RabbitMQSongListener.Domain.Entities;

namespace RabbitMQSongListener.Infrastructure.Persistence.Configurations;

public class SongConfiguration : IEntityTypeConfiguration<Song>
{
    public void Configure(EntityTypeBuilder<Song> builder)
    {
        builder.ToTable("Songs");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.Artist)
            .HasMaxLength(200);

        builder.Property(s => s.Album)
            .HasMaxLength(200);

        builder.Property(s => s.Genre)
            .HasMaxLength(100);

        builder.Property(s => s.FilePath)
            .IsRequired()
            .HasMaxLength(500);
    }
}
