using Accounting.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Product;

public class ProductModelUnitConfiguration : IEntityTypeConfiguration<clsProductModelUnit>
{
    public void Configure(EntityTypeBuilder<clsProductModelUnit> builder)
    {
        builder.HasIndex(x => new { x.ProductModelId, x.UnitId })
            .IsUnique()
            .HasFilter("[IsActive] = 1");
    }
}