using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiscordGather.Data.Config;

public sealed class PollConfig : IEntityTypeConfiguration<Poll>
{
    public void Configure(EntityTypeBuilder<Poll> b)
    {
        b.HasKey(x => x.Id);
        b.HasIndex(x => new { x.GuildId, x.Year, x.Month }).IsUnique();
        b.Property(x => x.CreatedAt).HasColumnType("timestamp with time zone");
        b.Property(x => x.ExpiresAt).HasColumnType("timestamp with time zone");
        b.HasMany<PollChoice>().WithOne(x => x.Poll!).HasForeignKey(x => x.PollId).OnDelete(DeleteBehavior.Cascade);
    }
}