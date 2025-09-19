using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.StoreHouseReceipt;

public class ProductModelStoreHouseReceiptConfiguration : IEntityTypeConfiguration<clsProductModelStoreHouseReceipt>
{
    public void Configure(EntityTypeBuilder<clsProductModelStoreHouseReceipt> builder)
    {
        builder.HasIndex(x => x.JpPurchaseItemId)
            .IsUnique()
            .HasFilter($"[{nameof(clsProductModelStoreHouseReceipt.IsDeleted)}] = 0 AND [{nameof(clsProductModelStoreHouseReceipt.JpPurchaseItemId)}] IS NOT NULL");
    }
}