using DiscordGather.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DiscordGather.Services.Health;

public sealed class DbHealthCheck(AppDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken token = default)
    {
        try
        {
            var can = await db.Database.CanConnectAsync(token);
            return can ? HealthCheckResult.Healthy("DB reachable") : HealthCheckResult.Unhealthy("DB unreachable");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("DB error", ex);
        }
    }
}