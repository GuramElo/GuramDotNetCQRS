using Microsoft.EntityFrameworkCore;
using OrderService.Entities;

namespace OrderService.Db;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Order> Orders { get; set; }
}
