using Accounting.Domain.Entities.Visitor;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Visitor;

public class VisitorGuildConfiguration : IEntityTypeConfiguration<clsVisitorGuild>
{
    public void Configure(EntityTypeBuilder<clsVisitorGuild> builder)
    {
        builder.HasKey(x => new { x.GuildId, x.VisitorId });
    }
}