using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace DiscordGather.Telemetry;

public static class AppTelemetry
{
    public const string ActivitySourceName = "DiscordGather";
    public const string MeterName = "DiscordGather";
    public static readonly ActivitySource ActivitySource = new(ActivitySourceName);
    public static readonly Meter Meter = new(MeterName);
    public static readonly Counter<int> PollCreatedCounter = Meter.CreateCounter<int>("polls_created_total");
    public static readonly Counter<int> VoteAddedCounter = Meter.CreateCounter<int>("poll_votes_added_total");
    public static readonly Counter<int> VoteRemovedCounter = Meter.CreateCounter<int>("poll_votes_removed_total");
    public static readonly Counter<int> ReminderSentCounter = Meter.CreateCounter<int>("poll_reminders_sent_total");
    public static readonly Histogram<double> ReactionHandlingMs = Meter.CreateHistogram<double>("reaction_handling_ms");
    public static readonly Histogram<double> EmbedEditMs = Meter.CreateHistogram<double>("embed_edit_ms");
}