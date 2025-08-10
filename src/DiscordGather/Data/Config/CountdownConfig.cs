using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiscordGather.Data.Config;

public sealed class CountdownConfig : IEntityTypeConfiguration<Countdown>
{
    public void Configure(EntityTypeBuilder<Countdown> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.TargetAt).HasColumnType("timestamp with time zone");
        b.HasIndex(x => new { x.GuildId, x.ChannelId });
    }
}