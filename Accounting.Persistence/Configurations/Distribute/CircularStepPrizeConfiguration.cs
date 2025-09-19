using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Distribute;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Distribute;

public class CircularStepPrizeConfiguration : IEntityTypeConfiguration<clsCircularStepPrize>
{
    public void Configure(EntityTypeBuilder<clsCircularStepPrize> builder)
    {
        builder.HasIndex(x => new { x.CircularStepId, x.ProductModelId, x.UnitId})
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0");
    }
}