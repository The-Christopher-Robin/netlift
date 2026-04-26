namespace InventoryApi.Models;

public class InventoryItem
{
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int QuantityOnHand { get; set; }
    public int ReorderLevel { get; set; }
    public string Warehouse { get; set; } = "Primary";
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}

public class UpdateStockRequest
{
    public int QuantityChange { get; set; }
    public string Reason { get; set; } = string.Empty;
}
