using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.SellFactor;

public class SellFactorOtherCurrencyConfiguration : IEntityTypeConfiguration<clsSellFactorOtherCurrency>
{
    public void Configure(EntityTypeBuilder<clsSellFactorOtherCurrency> builder)
    {
        builder.HasIndex(x => new { x.SellFactorId, x.CurrencyTypeId })
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0");
    }
}