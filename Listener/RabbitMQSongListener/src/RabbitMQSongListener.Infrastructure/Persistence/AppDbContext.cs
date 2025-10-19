using System.Reflection;
using Microsoft.EntityFrameworkCore;
using RabbitMQSongListener.Domain.Entities;

namespace RabbitMQSongListener.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Song> Songs { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
