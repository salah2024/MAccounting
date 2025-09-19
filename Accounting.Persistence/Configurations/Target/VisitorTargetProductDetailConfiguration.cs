using Accounting.Domain.Entities.Target;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Target;

public class VisitorTargetProductDetailConfiguration : IEntityTypeConfiguration<clsVisitorTargetProductDetail>
{
    public void Configure(EntityTypeBuilder<clsVisitorTargetProductDetail> builder)
    {
        builder.HasIndex(x => new { x.VisitorTargetProductId, x.UnitId })
            .IsUnique()
            .HasFilter($"[{nameof(clsVisitorTargetProductDetail.IsDeleted)}] = 0");
    }
}