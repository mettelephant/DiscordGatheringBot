// Services/DiscordConnectionMonitor.cs

using NodaTime;

namespace DiscordGather.Services;

// Primary-ctor for DI; IClock makes it testable.
public sealed class DiscordConnectionMonitor(IClock clock)
{
    private readonly IClock _clock = clock;

    // 0 = disconnected, 1 = connected. (volatile int is allowed)
    private volatile int _connected;

    // Last event time stored as Unix epoch milliseconds (volatile long is allowed)
    private long _lastEventEpochMs;

    // ---- Readers ------------------------------------------------------------

    public bool IsConnected
    {
        get
        {
            var connected = _connected;
            return Volatile.Read(ref connected) == 1;
        }
    }

    public Instant LastEventInstant
        => Instant.FromUnixTimeMilliseconds(Interlocked.Read(ref _lastEventEpochMs));


    // ---- Writers ------------------------------------------------------------

    public void MarkConnected()
    {
        Interlocked.Exchange(ref _connected, 1);
        Interlocked.Exchange(ref _lastEventEpochMs, _clock.GetCurrentInstant().ToUnixTimeMilliseconds());
    }

    public void MarkEvent()
    {
        Interlocked.Exchange(ref _lastEventEpochMs, _clock.GetCurrentInstant().ToUnixTimeMilliseconds());
    }

    public void MarkDisconnected()
    {
        Interlocked.Exchange(ref _connected, 0);
    }

    public bool IsHealthy(Duration staleThreshold)
    {
        var location = _connected;
        var connected = Volatile.Read(ref location) == 1;
        if (!connected) return false;

        var nowMs = _clock.GetCurrentInstant().ToUnixTimeMilliseconds();
        var lastMs = Volatile.Read(ref _lastEventEpochMs);
        return nowMs - lastMs <= staleThreshold.TotalMilliseconds;
    }
}