using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RabbitMQAlbumListener.Domain.Entities;

namespace RabbitMQAlbumListener.Infrastructure.Persistence.Configurations;

public class AlbumConfiguration : IEntityTypeConfiguration<Album>
{
    public void Configure(EntityTypeBuilder<Album> builder)
    {
        builder.ToTable("Albums");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Artist)
            .HasMaxLength(200);

        builder.Property(a => a.Genre)
            .HasMaxLength(100);

        builder.Property(a => a.CoverImage)
            .HasMaxLength(500);

        builder.Property(a => a.Label)
            .HasMaxLength(200);
    }
}
