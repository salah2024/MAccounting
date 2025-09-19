using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.SellFactor;

public class InvoiceDraftConfiguration : IEntityTypeConfiguration<clsInvoiceDraft>
{
    public void Configure(EntityTypeBuilder<clsInvoiceDraft> builder)
    {
        builder.HasIndex(x => new { x.UserId, x.IsConfirm })
            .IsUnique()
            .HasFilter($"[{nameof(clsInvoiceDraft.IsConfirm)}] = 0");
    }
}