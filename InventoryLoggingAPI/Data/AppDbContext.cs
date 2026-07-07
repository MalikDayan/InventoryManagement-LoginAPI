using InventoryLoggingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryLoggingAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Inventory> Inventories { get; set; }

        public DbSet<ApiLog> ApiLogs { get; set; }

        public DbSet<User> Users { get; set; }
    }
}