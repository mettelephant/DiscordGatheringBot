namespace DiscordGather;

public record ServiceOptions
{
    public string Name { get; init; } = "DiscordGather";
    public string Version { get; init; } = "0.0.0";
}

public record BotOptions
{
    public string Token { get; init; } = string.Empty;
    public ulong ApplicationId { get; init; }
    public ulong? DefaultGuildId { get; init; }
}

public record PersistentSettings
{
    public int DailyUpdateHourUtc { get; init; } = 6;
    public int PollReminderDaysBefore { get; init; } = 3;
}