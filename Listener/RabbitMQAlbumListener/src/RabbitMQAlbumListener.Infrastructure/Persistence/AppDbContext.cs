using System.Reflection;
using Microsoft.EntityFrameworkCore;
using RabbitMQAlbumListener.Domain.Entities;

namespace RabbitMQAlbumListener.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Album> Albums { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
