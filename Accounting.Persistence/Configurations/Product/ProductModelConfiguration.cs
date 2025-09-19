using Accounting.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Product;

public class ProductModelConfiguration : IEntityTypeConfiguration<clsProductModel>
{
    public void Configure(EntityTypeBuilder<clsProductModel> builder)
    {
        builder.HasIndex(x => x.JpProductId)
            .IsUnique()
            .HasFilter($"[{nameof(clsProductModel.JpProductId)}] IS NOT NULL AND [{nameof(clsProductModel.IsDeleted)}] = 0");
    }
}