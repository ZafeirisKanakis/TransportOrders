using Microsoft.EntityFrameworkCore;
using TransportOrders.Api.Models;

namespace TransportOrders.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TransportOrder> TransportOrders => Set<TransportOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TransportOrder>()
            .Property(o => o.Status)
            .HasConversion<string>();

        modelBuilder.Entity<TransportOrder>()
            .Property(o => o.Version)
            .IsRowVersion();   // Npgsql maps this to PostgreSQL's xmin
    }
}