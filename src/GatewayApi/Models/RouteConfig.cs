namespace GatewayApi.Models;

public class RouteConfig
{
    public string ServiceName { get; set; } = string.Empty;
    public string Prefix { get; set; } = string.Empty;
    public string UpstreamUrl { get; set; } = string.Empty;
    public bool IsHealthy { get; set; } = true;
}

public class HealthStatus
{
    public string Service { get; set; } = string.Empty;
    public string Status { get; set; } = "healthy";
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
}
