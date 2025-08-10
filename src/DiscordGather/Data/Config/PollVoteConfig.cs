using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiscordGather.Data.Config;

public sealed class PollVoteConfig : IEntityTypeConfiguration<PollVote>
{
    public void Configure(EntityTypeBuilder<PollVote> b)
    {
        b.HasKey(x => x.Id);
        b.HasIndex(x => new { x.PollId, x.ChoiceId, x.UserId }).IsUnique();
        b.Property(x => x.VotedAt).HasColumnType("timestamp with time zone");
    }
}