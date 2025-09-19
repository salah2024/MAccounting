using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Document;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Document;

public class DocumentConfiguration : IEntityTypeConfiguration<clsDocument>
{
    public void Configure(EntityTypeBuilder<clsDocument> builder)
    {
        builder.HasIndex(x => x.JpDocumentId)
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0 AND [{nameof(clsDocument.JpDocumentId)}] IS NOT NULL");

        builder.HasIndex(x => x.JpDocumentNumber)
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0 AND [{nameof(clsDocument.JpDocumentNumber)}] IS NOT NULL");
    }
}