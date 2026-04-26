using InventoryApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private static readonly List<InventoryItem> Items = new()
    {
        new InventoryItem { Sku = "SKU-001", ProductName = "Wireless Mouse", QuantityOnHand = 150, ReorderLevel = 25 },
        new InventoryItem { Sku = "SKU-002", ProductName = "Mechanical Keyboard", QuantityOnHand = 75, ReorderLevel = 15 },
        new InventoryItem { Sku = "SKU-003", ProductName = "USB-C Hub", QuantityOnHand = 200, ReorderLevel = 30 }
    };

    [HttpGet]
    public ActionResult<IEnumerable<InventoryItem>> GetAll() => Ok(Items);

    [HttpGet("{sku}")]
    public ActionResult<InventoryItem> GetBySku(string sku)
    {
        var item = Items.FirstOrDefault(i => i.Sku == sku);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPut("{sku}")]
    public ActionResult<InventoryItem> UpdateStock(string sku, [FromBody] UpdateStockRequest request)
    {
        var item = Items.FirstOrDefault(i => i.Sku == sku);
        if (item is null) return NotFound();
        item.QuantityOnHand += request.QuantityChange;
        item.LastUpdated = DateTime.UtcNow;
        return Ok(item);
    }

    [HttpGet("low-stock")]
    public ActionResult<IEnumerable<InventoryItem>> GetLowStock() =>
        Ok(Items.Where(i => i.QuantityOnHand <= i.ReorderLevel));
}
