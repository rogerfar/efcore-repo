using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1;

internal class DataContext : DbContext
{
    public DbSet<Entity> Entities { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Server=127.0.0.1;Database=test;Username=postgres;Password=postgres;Include Error Detail=true");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Entity>(chatMessage =>
        {
            chatMessage.HasKey(m => m.Id);

            chatMessage.OwnsOne(m => m.MetaData, m =>
            {
                m.ToJson();
            });
        });
    }
}

public class Entity
{
    public Guid Id { get; set; }

    public EntityMetaData MetaData { get; set; }
}

public class EntityMetaData
{
    public required Dictionary<String, String?>? Parameters { get; set; }
}
