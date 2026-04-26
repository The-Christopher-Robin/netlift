using OrderApi.Models;

namespace OrderApi.Services;

public interface IOrderRepository
{
    IEnumerable<Order> GetAll();
    Order? GetById(string id);
    Order Create(Order order);
    Order? UpdateStatus(string id, string status);
}

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = new()
    {
        new Order
        {
            Id = "ord-001", CustomerId = "cust-001", Status = "Completed", TotalAmount = 119.98m,
            Items = new List<OrderItem>
            {
                new() { ProductId = "prod-001", ProductName = "Wireless Mouse", Quantity = 2, UnitPrice = 29.99m },
                new() { ProductId = "prod-003", ProductName = "USB-C Hub", Quantity = 1, UnitPrice = 49.99m }
            }
        }
    };

    public IEnumerable<Order> GetAll() => _orders.AsReadOnly();

    public Order? GetById(string id) => _orders.FirstOrDefault(o => o.Id == id);

    public Order Create(Order order)
    {
        order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);
        _orders.Add(order);
        return order;
    }

    public Order? UpdateStatus(string id, string status)
    {
        var order = GetById(id);
        if (order is null) return null;
        order.Status = status;
        return order;
    }
}
