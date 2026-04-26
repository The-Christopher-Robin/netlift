namespace ReportingApi.Models;

public class SalesReport
{
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public string Period { get; set; } = string.Empty;
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public decimal AverageOrderValue { get; set; }
    public List<SalesBreakdown> Breakdown { get; set; } = new();
}

public class SalesBreakdown
{
    public string Category { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int OrderCount { get; set; }
}

public class InventoryReport
{
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public int TotalSkus { get; set; }
    public int LowStockItems { get; set; }
    public int OutOfStockItems { get; set; }
    public decimal TotalInventoryValue { get; set; }
}
