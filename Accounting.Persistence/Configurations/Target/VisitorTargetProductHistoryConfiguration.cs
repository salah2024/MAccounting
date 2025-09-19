using Accounting.Domain.Entities.Commons.Enums;
using Accounting.Domain.Entities.Target;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Target;

public class VisitorTargetProductHistoryConfiguration : IEntityTypeConfiguration<clsVisitorTargetProductHistory>
{
    public void Configure(EntityTypeBuilder<clsVisitorTargetProductHistory> builder)
    {
        builder.HasIndex(x => x.VisitorTargetProductId)
            .IsUnique()
            .HasFilter($"[{nameof(clsVisitorTargetHistory.OperationType)}] = {(byte)HistoryOperationType.Create}");
    }
}