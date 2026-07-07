using InventoryLoggingAPI.Data;
using InventoryLoggingAPI.DTOs;
using InventoryLoggingAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryLoggingAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public InventoryController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        private string GetCurrentUserName()
        {
            return User.Identity?.Name ?? "Unknown User";
        }

       
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userName = GetCurrentUserName();

            var items = await _dbContext.Inventories
                .Where(x => !x.IsDeleted) 
                .Select(x => new
                {
                    x.Id,
                    x.ItemName,
                    x.ItemPrice,
                    x.ItemQuantity,
                    x.ExpiryDate,
                    x.CreatedAt,
                    x.AddedBy,
                    x.ModifiedBy,
                    x.ModifiedAt
                })
                .ToListAsync();

            return Ok(new
            {
                message = $"{userName} fetched all inventory items successfully",
                performedBy = userName,
                action = "Get All Inventory",
                data = items
            });
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userName = GetCurrentUserName();

            var item = await _dbContext.Inventories
                .Where(x => x.Id == id && !x.IsDeleted)
                .Select(x => new
                {
                    x.Id,
                    x.ItemName,
                    x.ItemPrice,
                    x.ItemQuantity,
                    x.ExpiryDate,
                    x.CreatedAt,
                    x.AddedBy,
                    x.ModifiedBy,
                    x.ModifiedAt
                })
                .FirstOrDefaultAsync();

            if (item == null)
            {
                return NotFound(new
                {
                    code = "404",
                    message = $"{userName} tried to fetch inventory item, but item was not found",
                    performedBy = userName,
                    action = "Get Inventory By Id",
                    data = (object?)null
                });
            }

            return Ok(new
            {
                code = "200",
                message = $"{userName} fetched inventory item successfully",
                performedBy = userName,
                action = "Get Inventory By Id",
                data = item
            });
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] InventoryCreateDto request)
        {
            var userName = GetCurrentUserName();

            if (request == null)
            {
                return BadRequest(new
                {
                    code = "400",
                    message = "Invalid inventory data",
                    performedBy = userName,
                    action = "Add Inventory",
                    data = (object?)null
                });
            }

            // Validation checks
            if (request.ItemPrice <= 0)
            {
                return BadRequest(new
                {
                    code = "400",
                    message = "Item price must be greater than zero.",
                    performedBy = userName,
                    action = "Add Inventory",
                    data = (object?)null
                });
            }

            if (request.ItemQuantity <= 0)
            {
                return BadRequest(new
                {
                    code = "400",
                    message = "Item quantity must be greater than zero.",
                    performedBy = userName,
                    action = "Add Inventory",
                    data = (object?)null
                });
            }

            var inventory = new Inventory
            {
                ItemName = request.ItemName,
                ItemPrice = request.ItemPrice,
                ItemQuantity = request.ItemQuantity,
                ExpiryDate = request.ExpiryDate,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                AddedBy = userName,
                ModifiedBy = null,
                ModifiedAt = null,
                DeletedBy = null,
                DeletedAt = null
            };

            _dbContext.Inventories.Add(inventory);
            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                code = "200",
                message = $"{userName} added this inventory item successfully",
                performedBy = userName,
                action = "Add Inventory",
                data = new
                {
                    inventory.Id,
                    inventory.ItemName,
                    inventory.ItemPrice,
                    inventory.ItemQuantity,
                    inventory.ExpiryDate,
                    inventory.CreatedAt,
                    inventory.AddedBy
                }
            });
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] InventoryUpdateDto request)
        {
            var userName = GetCurrentUserName();

            if (request == null)
            {
                return BadRequest(new
                {
                    code = "400",
                    message = "Invalid inventory data",
                    performedBy = userName,
                    action = "Update Inventory",
                    data = (object?)null
                });
            }

            var existingItem = await _dbContext.Inventories
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (existingItem == null)
            {
                return NotFound(new
                {
                    code = "404",
                    message = $"{userName} tried to update inventory item, but item was not found",
                    performedBy = userName,
                    action = "Update Inventory",
                    data = (object?)null
                });
            }

            existingItem.ItemName = request.ItemName;
            existingItem.ItemPrice = request.ItemPrice;
            existingItem.ItemQuantity = request.ItemQuantity;
            existingItem.ExpiryDate = request.ExpiryDate;

            existingItem.ModifiedBy = userName;
            existingItem.ModifiedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                code = "200",
                message = $"{userName} modified this inventory item successfully",
                performedBy = userName,
                action = "Update Inventory",
                data = new
                {
                    existingItem.Id,
                    existingItem.ItemName,
                    existingItem.ItemPrice,
                    existingItem.ItemQuantity,
                    existingItem.ExpiryDate,
                    existingItem.CreatedAt,
                    existingItem.AddedBy,
                    existingItem.ModifiedBy,
                    existingItem.ModifiedAt
                }
            });
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userName = GetCurrentUserName();

            var item = await _dbContext.Inventories
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (item == null)
            {
                return NotFound(new
                {
                    code = "404",
                    message = $"{userName} tried to delete inventory item, but item was not found",
                    performedBy = userName,
                    action = "Delete Inventory",
                    data = (object?)null
                });
            }

            item.IsDeleted = true;
            item.DeletedBy = userName;
            item.DeletedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                code = "200",
                message = $"{userName} deleted this inventory item successfully",
                performedBy = userName,
                action = "Delete Inventory",
                data = new
                {
                    item.Id,
                    item.ItemName,
                    item.ItemPrice,
                    item.ItemQuantity,
                    item.DeletedBy,
                    item.DeletedAt
                }
            });
        }
    }
}