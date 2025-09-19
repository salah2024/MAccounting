using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.StoreHouseReceipt;

public class StoreHouseReceiptConfiguration : IEntityTypeConfiguration<clsStoreHouseReceipt>
{
    public void Configure(EntityTypeBuilder<clsStoreHouseReceipt> builder)
    {
        builder.HasIndex(x => x.JpPurchaseId)
            .IsUnique()
            .HasFilter($"[{nameof(clsStoreHouseReceipt.IsDeleted)}] = 0 AND [{nameof(clsStoreHouseReceipt.JpPurchaseId)}] IS NOT NULL");

        builder.HasIndex(x => x.JpPurchaseNumber)
            .IsUnique()
            .HasFilter($"[{nameof(clsStoreHouseReceipt.IsDeleted)}] = 0 AND [{nameof(clsStoreHouseReceipt.JpPurchaseNumber)}] IS NOT NULL");
    }
}