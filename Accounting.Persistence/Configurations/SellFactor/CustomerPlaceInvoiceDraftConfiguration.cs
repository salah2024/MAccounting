using Accounting.Domain.Entities.SellFactor;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.SellFactor;

public class CustomerPlaceInvoiceDraftConfiguration : IEntityTypeConfiguration<clsCustomerPlaceInvoiceDraft>
{
    public void Configure(EntityTypeBuilder<clsCustomerPlaceInvoiceDraft> builder)
    {
        builder.HasIndex(x => new { x.CustomerPlaceId, x.IsConfirm })
            .IsUnique()
            .HasFilter($"[{nameof(clsInvoiceDraft.IsConfirm)}] = 0");
    }
}