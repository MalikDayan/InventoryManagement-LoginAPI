using InventoryLoggingAPI.Data;
using InventoryLoggingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryLoggingAPI.Services
{
    public class DbContextService : IDbContextService
    {
        private readonly AppDbContext _dbContext;

        public DbContextService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Get all inventories
        public async Task<List<Inventory>> GetAllInventories()
        {
            return await _dbContext.Inventories
                .Where(x => !x.IsDeleted)  // Ensures only non-deleted items are fetched
                .ToListAsync();  // Converts the result into a list asynchronously
        }
    }
}