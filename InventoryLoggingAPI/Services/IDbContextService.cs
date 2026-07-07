using InventoryLoggingAPI.Models;

namespace InventoryLoggingAPI.Services
{
    public interface IDbContextService
    {
        Task<List<Inventory>> GetAllInventories();
    }
}