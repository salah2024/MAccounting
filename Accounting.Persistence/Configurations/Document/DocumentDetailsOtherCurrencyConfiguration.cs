using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Document;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Document;

public class DocumentDetailsOtherCurrencyConfiguration : IEntityTypeConfiguration<clsDocumentDetailsOtherCurrency>
{
    public void Configure(EntityTypeBuilder<clsDocumentDetailsOtherCurrency> builder)
    {
            builder.HasIndex(x => new { x.DocumentDetailsId, x.CurrencyTypeId })
                .IsUnique()
                .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0");
        }
}