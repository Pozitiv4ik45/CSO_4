using Microsoft.EntityFrameworkCore;
using TeaWebApi.Models;

namespace TeaWebApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Tea> Teas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tea>()
            .HasIndex(t => t.Name)
            .IsUnique();

    }
}