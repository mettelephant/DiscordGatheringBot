// (same as previous build; omitted for brevity)

namespace DiscordGather.Services;

public sealed class PollService : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return Task.CompletedTask;
    }
}