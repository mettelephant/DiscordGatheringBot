using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiscordGather.Data.Config;

public sealed class PollChoiceConfig : IEntityTypeConfiguration<PollChoice>
{
    public void Configure(EntityTypeBuilder<PollChoice> b)
    {
        b.HasKey(x => x.Id);
        b.HasIndex(x => new { x.PollId, x.Date }).IsUnique();
        b.Property(x => x.Date).HasColumnType("date");
    }
}