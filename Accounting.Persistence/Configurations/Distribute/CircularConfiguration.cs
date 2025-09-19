using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Distribute;
using Accounting.Domain.Entities.RouteManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Distribute;

public class CircularConfiguration : IEntityTypeConfiguration<clsCircular>
{
    public void Configure(EntityTypeBuilder<clsCircular> builder)
    {
        builder.HasIndex(x => x.Code)
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0");

        builder.HasIndex(x => x.ProductModelId)
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0" +
                       $" AND [{nameof(clsCircular.ProductModelId)}] IS NOT NULL");

        builder.HasIndex(x => x.CategoryId)
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0" +
                       $" AND [{nameof(clsCircular.CategoryId)}] IS NOT NULL");

        // فقط یک بخشنامه باید برای فاکتور وجود داشته باشد
        // پس باید فقط یک رکورد داشته باشیم که
        // CategoryId and ProductModelId
        // آن دو نال باشد
        builder.HasIndex(x => new { x.CategoryId, x.ProductModelId })
            .IsUnique()
            .HasFilter($"[{nameof(clsBaseEntity.IsDeleted)}] = 0 " +
                       $"AND [{nameof(clsCircular.CategoryId)}] IS NULL " +
                       $"AND [{nameof(clsCircular.ProductModelId)}] IS NULL");
    }
}