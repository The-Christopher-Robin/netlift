using Microsoft.AspNetCore.Mvc;
using ReportingApi.Models;

namespace ReportingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    [HttpGet("sales")]
    public ActionResult<SalesReport> GetSalesReport([FromQuery] string period = "monthly") =>
        Ok(new SalesReport
        {
            Period = period,
            TotalRevenue = 45230.50m,
            TotalOrders = 312,
            AverageOrderValue = 145.00m,
            Breakdown = new List<SalesBreakdown>
            {
                new() { Category = "Electronics", Revenue = 28500.00m, OrderCount = 185 },
                new() { Category = "Accessories", Revenue = 12430.50m, OrderCount = 98 },
                new() { Category = "Software", Revenue = 4300.00m, OrderCount = 29 }
            }
        });

    [HttpGet("inventory")]
    public ActionResult<InventoryReport> GetInventoryReport() =>
        Ok(new InventoryReport
        {
            TotalSkus = 156,
            LowStockItems = 12,
            OutOfStockItems = 3,
            TotalInventoryValue = 234500.00m
        });
}
