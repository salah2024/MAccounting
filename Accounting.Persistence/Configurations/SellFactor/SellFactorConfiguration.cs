using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.SellFactor;

public class SellFactorConfiguration : IEntityTypeConfiguration<clsSellFactor>
{
    public void Configure(EntityTypeBuilder<clsSellFactor> builder)
    {
        builder.HasIndex(x => x.JpSellFactorId)
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0 AND [{nameof(clsSellFactor.JpSellFactorId)}] IS NOT NULL");

        builder.HasIndex(x => x.JpSellFactorNumber)
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0 AND [{nameof(clsSellFactor.JpSellFactorNumber)}] IS NOT NULL");
    }
}