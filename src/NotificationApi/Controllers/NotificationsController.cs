using Microsoft.AspNetCore.Mvc;
using NotificationApi.Models;

namespace NotificationApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private static readonly List<Notification> Notifications = new()
    {
        new Notification { Id = "ntf-001", UserId = "usr-001", Title = "Order Shipped", Message = "Your order ord-001 has been shipped.", Channel = "Email" }
    };

    [HttpGet("{userId}")]
    public ActionResult<IEnumerable<Notification>> GetByUser(string userId) =>
        Ok(Notifications.Where(n => n.UserId == userId));

    [HttpPost]
    public ActionResult<Notification> Send([FromBody] SendNotificationRequest request)
    {
        var notification = new Notification
        {
            UserId = request.UserId,
            Title = request.Title,
            Message = request.Message,
            Channel = request.Channel
        };
        Notifications.Add(notification);
        return Created($"/api/notifications/{notification.Id}", notification);
    }

    [HttpPut("{id}/read")]
    public IActionResult MarkAsRead(string id)
    {
        var notification = Notifications.FirstOrDefault(n => n.Id == id);
        if (notification is null) return NotFound();
        notification.IsRead = true;
        return Ok(notification);
    }
}
