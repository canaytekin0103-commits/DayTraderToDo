// Entity Framework DbContext - veritabanı bağlantısı ve tablolar burada tanımlanır
using Microsoft.EntityFrameworkCore;
using TraderToDo.Api.Models;

namespace TraderToDo.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Her DbSet bir veritabanı tablosuna karşılık gelir
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Trade> Trades => Set<Trade>();
    public DbSet<Strategy> Strategies => Set<Strategy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // TaskItem sınıfı "Tasks" tablosuna map edilir
        modelBuilder.Entity<TaskItem>().ToTable("Tasks");

        // Enum değerleri string olarak saklanır (okunması kolay)
        modelBuilder.Entity<TaskItem>()
            .Property(t => t.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Trade>()
            .Property(t => t.Direction)
            .HasConversion<string>();

        modelBuilder.Entity<Trade>()
            .Property(t => t.Result)
            .HasConversion<string>();
    }
}
