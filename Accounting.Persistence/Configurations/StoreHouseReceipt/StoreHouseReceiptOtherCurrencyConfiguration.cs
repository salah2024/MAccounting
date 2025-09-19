using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.StoreHouseReceipt;

public class StoreHouseReceiptOtherCurrencyConfiguration : IEntityTypeConfiguration<clsStoreHouseReceiptOtherCurrency>
{
    public void Configure(EntityTypeBuilder<clsStoreHouseReceiptOtherCurrency> builder)
    {
        builder.HasIndex(x => new { x.StoreHouseReceiptId, x.CurrencyTypeId })
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0");
    }
}
