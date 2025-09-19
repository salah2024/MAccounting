using Accounting.Domain.Entities.SellFactor;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.SellFactor;

public class ProductModelStockSellFactorConfiguration : IEntityTypeConfiguration<clsProductModelStockSellFactor>
{
    public void Configure(EntityTypeBuilder<clsProductModelStockSellFactor> builder)
    {
        builder.HasIndex(x => x.JpSellFactorItemId)
            .IsUnique()
            .HasFilter($"[{nameof(clsProductModelStockSellFactor.IsDeleted)}] = 0 AND [{nameof(clsProductModelStockSellFactor.JpSellFactorItemId)}] IS NOT NULL");
    }
}