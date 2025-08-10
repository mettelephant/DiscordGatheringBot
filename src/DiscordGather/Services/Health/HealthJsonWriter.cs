using System.Text.Json;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DiscordGather.Services.Health;

public static class HealthJsonWriter
{
    public static async Task WriteResponse(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";
        var env = context.RequestServices.GetRequiredService<IHostEnvironment>();
        var config = context.RequestServices.GetRequiredService<IConfiguration>();
        var svcName = config["Service:Name"] ?? "DiscordGather";
        var svcVersion = config["Service:Version"] ?? "0.0.0";
        var obj = new
        {
            service = new { name = svcName, version = svcVersion, environment = env.EnvironmentName },
            status = report.Status.ToString(),
            totalDurationMs = report.TotalDuration.TotalMilliseconds,
            entries = report.Entries.ToDictionary(
                e => e.Key,
                e => new
                {
                    status = e.Value.Status.ToString(),
                    durationMs = e.Value.Duration.TotalMilliseconds,
                    description = e.Value.Description,
                    data = e.Value.Data
                })
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(obj));
    }
}