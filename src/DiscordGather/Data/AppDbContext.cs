using Microsoft.EntityFrameworkCore;

namespace DiscordGather.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Countdown> Countdowns => Set<Countdown>();
    public DbSet<Poll> Polls => Set<Poll>();
    public DbSet<PollChoice> PollChoices => Set<PollChoice>();
    public DbSet<PollVote> PollVotes => Set<PollVote>();
    public DbSet<GuildPollSettings> GuildPollSettings => Set<GuildPollSettings>();
    public DbSet<UserPollPreference> UserPollPreferences => Set<UserPollPreference>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
