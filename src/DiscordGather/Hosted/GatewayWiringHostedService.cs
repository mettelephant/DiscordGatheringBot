using DiscordGather.Services;
using NetCord.Gateway;

namespace DiscordGather.Hosted;

public sealed class GatewayWiringHostedService(
    IServiceProvider services,
    DiscordConnectionMonitor monitor,
    ILogger<GatewayWiringHostedService> logger) : IHostedService
{
    private GatewayClient? _client;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _client = services.GetService<GatewayClient>();
        if (_client is null)
        {
            logger.LogWarning("GatewayClient not found; Discord health will read as down");
            return Task.CompletedTask;
        }

        _client.Ready += OnReadyAsync;
        _client.MessageReactionAdd += OnReactionAddAsync;
        _client.MessageReactionRemove += OnReactionRemoveAsync;
        _client.Disconnect += OnDisconnectAsync;
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        if (_client is not null)
        {
            _client.Ready -= OnReadyAsync;
            _client.MessageReactionAdd -= OnReactionAddAsync;
            _client.MessageReactionRemove -= OnReactionRemoveAsync;
            _client.Disconnect -= OnDisconnectAsync;
        }

        return Task.CompletedTask;
    }

    private ValueTask OnReadyAsync(ReadyEventArgs _)
    {
        monitor.MarkConnected();
        logger.LogInformation("Gateway ready");
        return ValueTask.CompletedTask;
    }

    private ValueTask OnDisconnectAsync(DisconnectEventArgs arg)
    {
        monitor.MarkDisconnected();
        logger.LogWarning("Gateway disconnected");
        return ValueTask.CompletedTask;
    }

    private ValueTask OnReactionAddAsync(MessageReactionAddEventArgs _)
    {
        monitor.MarkEvent();
        return ValueTask.CompletedTask;
    }

    private ValueTask OnReactionRemoveAsync(MessageReactionRemoveEventArgs _)
    {
        monitor.MarkEvent();
        return ValueTask.CompletedTask;
    }
}