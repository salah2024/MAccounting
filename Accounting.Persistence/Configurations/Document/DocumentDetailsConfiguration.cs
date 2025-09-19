using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Document;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Document;

public class DocumentDetailsConfiguration : IEntityTypeConfiguration<clsDocumentDetails>
{
    public void Configure(EntityTypeBuilder<clsDocumentDetails> builder)
    {
        builder.HasIndex(x => x.JpDocumentItemId)
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0 AND [{nameof(clsDocumentDetails.JpDocumentItemId)}] IS NOT NULL");
    }
}