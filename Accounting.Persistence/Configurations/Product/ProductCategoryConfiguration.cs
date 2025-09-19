using Accounting.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Product;

public class ProductCategoryConfiguration : IEntityTypeConfiguration<clsProductCategory>
{
    public void Configure(EntityTypeBuilder<clsProductCategory> builder)
    {
        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductCategories)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(x => new { x.ProductId, x.CategoryId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}