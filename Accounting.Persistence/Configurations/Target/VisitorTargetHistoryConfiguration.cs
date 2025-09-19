using Accounting.Domain.Entities.Commons.Enums;
using Accounting.Domain.Entities.Target;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Target;

public class VisitorTargetHistoryConfiguration : IEntityTypeConfiguration<clsVisitorTargetHistory>
{
    public void Configure(EntityTypeBuilder<clsVisitorTargetHistory> builder)
    {
        builder.HasIndex(x => x.VisitorTargetId)
            .IsUnique()
            .HasFilter($"[{nameof(clsVisitorTargetHistory.OperationType)}] = {(byte)HistoryOperationType.Create}");
    }
}