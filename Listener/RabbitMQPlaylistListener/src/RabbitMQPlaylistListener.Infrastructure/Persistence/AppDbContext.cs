using System.Reflection;
using Microsoft.EntityFrameworkCore;
using RabbitMQPlaylistListener.Domain.Entities;

namespace RabbitMQPlaylistListener.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Playlist> Playlists { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
