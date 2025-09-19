using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Distribute;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Distribute;

public class CircularStepConfiguration : IEntityTypeConfiguration<clsCircularStep>
{
    public void Configure(EntityTypeBuilder<clsCircularStep> builder)
    {
        builder.HasIndex(x => new { x.SellType, x.PrizeType})
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0");
    }
}