using System.Reflection;
using Microsoft.EntityFrameworkCore;
using RabbitMQVideoListener.Domain.Entities;

namespace RabbitMQVideoListener.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Video> Videos { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
