using Microsoft.Extensions.Diagnostics.HealthChecks;
using NodaTime;

namespace DiscordGather.Services.Health;

public sealed class DiscordHealthCheck(DiscordConnectionMonitor monitor) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken token = default)
    {
        var ok = monitor.IsHealthy(Duration.FromSeconds(60));
        return Task.FromResult(ok
            ? HealthCheckResult.Healthy("Gateway OK")
            : HealthCheckResult.Unhealthy("No recent gateway activity"));
    }
}