namespace InventoryLoggingAPI.Models
{
    public class Inventory
    {
        public int Id { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public decimal ItemPrice { get; set; }

        public int ItemQuantity { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? AddedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public string? DeletedBy { get; set; }

        public DateTime? DeletedAt { get; set; }
    }
}