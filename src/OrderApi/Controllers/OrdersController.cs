using Microsoft.AspNetCore.Mvc;
using OrderApi.Models;
using OrderApi.Services;

namespace OrderApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _repository;

    public OrdersController(IOrderRepository repository) => _repository = repository;

    [HttpGet]
    public ActionResult<IEnumerable<Order>> GetAll() => Ok(_repository.GetAll());

    [HttpGet("{id}")]
    public ActionResult<Order> GetById(string id)
    {
        var order = _repository.GetById(id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public ActionResult<Order> Create([FromBody] CreateOrderRequest request)
    {
        var order = new Order
        {
            CustomerId = request.CustomerId,
            Items = request.Items
        };
        var created = _repository.Create(order);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}/status")]
    public ActionResult<Order> UpdateStatus(string id, [FromBody] UpdateOrderStatusRequest request)
    {
        var updated = _repository.UpdateStatus(id, request.Status);
        return updated is null ? NotFound() : Ok(updated);
    }
}
