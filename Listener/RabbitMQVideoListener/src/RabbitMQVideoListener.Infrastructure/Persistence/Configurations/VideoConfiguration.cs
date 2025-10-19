using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RabbitMQVideoListener.Domain.Entities;

namespace RabbitMQVideoListener.Infrastructure.Persistence.Configurations;

public class VideoConfiguration : IEntityTypeConfiguration<Video>
{
    public void Configure(EntityTypeBuilder<Video> builder)
    {
        builder.ToTable("Videos");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(v => v.Description)
            .HasMaxLength(1000);

        builder.Property(v => v.Duration)
            .IsRequired();

        builder.Property(v => v.UploadedAt)
            .IsRequired();

        builder.Property(v => v.Category)
            .HasMaxLength(100);

        builder.HasIndex(v => v.UploadedBy);
    }
}
