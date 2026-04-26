using GatewayApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace GatewayApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GatewayController : ControllerBase
{
    private static readonly List<RouteConfig> Routes = new()
    {
        new RouteConfig { ServiceName = "catalog-api", Prefix = "/api/catalog", UpstreamUrl = "http://catalog-api:8080" },
        new RouteConfig { ServiceName = "order-api", Prefix = "/api/orders", UpstreamUrl = "http://order-api:8080" },
        new RouteConfig { ServiceName = "payment-api", Prefix = "/api/payments", UpstreamUrl = "http://payment-api:8080" },
        new RouteConfig { ServiceName = "user-api", Prefix = "/api/users", UpstreamUrl = "http://user-api:8080" },
        new RouteConfig { ServiceName = "notification-api", Prefix = "/api/notifications", UpstreamUrl = "http://notification-api:8080" },
        new RouteConfig { ServiceName = "inventory-api", Prefix = "/api/inventory", UpstreamUrl = "http://inventory-api:8080" },
        new RouteConfig { ServiceName = "reporting-api", Prefix = "/api/reports", UpstreamUrl = "http://reporting-api:8080" },
        new RouteConfig { ServiceName = "search-api", Prefix = "/api/search", UpstreamUrl = "http://search-api:8080" }
    };

    [HttpGet("routes")]
    public ActionResult<IEnumerable<RouteConfig>> GetRoutes() => Ok(Routes);

    [HttpGet("health")]
    public ActionResult<IEnumerable<HealthStatus>> GetHealth() =>
        Ok(Routes.Select(r => new HealthStatus
        {
            Service = r.ServiceName,
            Status = r.IsHealthy ? "healthy" : "unhealthy"
        }));

    [HttpGet("health/{service}")]
    public ActionResult<HealthStatus> GetServiceHealth(string service)
    {
        var route = Routes.FirstOrDefault(r => r.ServiceName == service);
        if (route is null) return NotFound();
        return Ok(new HealthStatus { Service = route.ServiceName, Status = route.IsHealthy ? "healthy" : "unhealthy" });
    }
}
