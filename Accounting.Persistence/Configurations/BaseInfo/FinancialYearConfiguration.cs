using Accounting.Domain.Entities.BaseInfo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.BaseInfo;

public class FinancialYearConfiguration : IEntityTypeConfiguration<clsFinancialYear>
{
    public void Configure(EntityTypeBuilder<clsFinancialYear> builder)
    {
        builder.HasIndex(x => x.IsOpen)
            .IsUnique()
            .HasFilter("[IsOpen] = 1");
    }
}