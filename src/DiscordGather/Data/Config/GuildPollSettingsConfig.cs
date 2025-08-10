using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiscordGather.Data.Config;

public sealed class GuildPollSettingsConfig : IEntityTypeConfiguration<GuildPollSettings>
{
    public void Configure(EntityTypeBuilder<GuildPollSettings> b)
    {
        b.HasKey(x => x.GuildId);
        b.Property(x => x.TimeZoneId).HasMaxLength(128);
    }
}