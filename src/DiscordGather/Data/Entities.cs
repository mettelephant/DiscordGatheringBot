using NodaTime;

namespace DiscordGather.Data;

public sealed class Countdown
{
    public int Id { get; set; }
    public ulong GuildId { get; set; }
    public ulong ChannelId { get; set; }
    public ulong CreatorId { get; set; }
    public Instant TargetAt { get; set; }
    public string Title { get; set; } = string.Empty;
    public int LastNotifiedDay { get; set; } = -1;
    public bool IsActive { get; set; } = true;
}

public sealed class Poll
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public ulong GuildId { get; set; }
    public ulong ChannelId { get; set; }
    public ulong? MessageId { get; set; }
    public Instant CreatedAt { get; set; }
    public Instant ExpiresAt { get; set; }
    public bool IsResolved { get; set; }
    public bool ReminderSent { get; set; }
}

public sealed class PollChoice
{
    public int Id { get; set; }
    public int PollId { get; set; }
    public Poll? Poll { get; set; }
    public LocalDate Date { get; set; }
}

public sealed class PollVote
{
    public int Id { get; set; }
    public int PollId { get; set; }
    public int ChoiceId { get; set; }
    public ulong UserId { get; set; }
    public Instant VotedAt { get; set; }
}

public sealed class GuildPollSettings
{
    public ulong GuildId { get; set; }
    public ulong PollChannelId { get; set; }
    public DayOfWeek PollDayOfWeek { get; set; }
    public string TimeZoneId { get; set; } = "UTC";
}

public sealed class UserPollPreference
{
    public int Id { get; set; }
    public ulong GuildId { get; set; }
    public ulong UserId { get; set; }
    public bool DmReminders { get; set; }
}