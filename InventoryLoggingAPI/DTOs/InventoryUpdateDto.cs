namespace InventoryLoggingAPI.DTOs
{
    public class InventoryUpdateDto
    {
        public string ItemName { get; set; } = string.Empty;

        public decimal ItemPrice { get; set; }

        public int ItemQuantity { get; set; }

        public DateTime? ExpiryDate { get; set; }
    }
}