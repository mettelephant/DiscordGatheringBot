using System.Collections.Concurrent;
using NodaTime;

namespace DiscordGather.Services;

public sealed class Debouncer(Duration interval, IClock clock)
{
    private readonly ConcurrentDictionary<string, Instant> _last = new();

    public bool ShouldRun(string key)
    {
        var now = clock.GetCurrentInstant();
        var last = _last.GetOrAdd(key, _ => Instant.MinValue);
        if (now - last < interval)
        {
            return false;
        }

        _last[key] = now;
        return true;

    }
}