using Microsoft.AspNetCore.Mvc;
using PaymentApi.Models;

namespace PaymentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private static readonly List<Payment> Payments = new()
    {
        new Payment { Id = "pay-001", OrderId = "ord-001", Amount = 119.98m, Status = "Completed", Method = "CreditCard" }
    };

    [HttpGet("{id}")]
    public ActionResult<Payment> GetById(string id)
    {
        var payment = Payments.FirstOrDefault(p => p.Id == id);
        return payment is null ? NotFound() : Ok(payment);
    }

    [HttpPost]
    public ActionResult<Payment> Process([FromBody] ProcessPaymentRequest request)
    {
        var payment = new Payment
        {
            OrderId = request.OrderId,
            Amount = request.Amount,
            Currency = request.Currency,
            Method = request.Method,
            Status = "Completed"
        };
        Payments.Add(payment);
        return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment);
    }

    [HttpPost("{id}/refund")]
    public ActionResult<Payment> Refund(string id)
    {
        var payment = Payments.FirstOrDefault(p => p.Id == id);
        if (payment is null) return NotFound();
        payment.Status = "Refunded";
        return Ok(payment);
    }
}
