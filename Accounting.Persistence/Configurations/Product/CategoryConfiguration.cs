using Accounting.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Product;

public class CategoryConfiguration : IEntityTypeConfiguration<clsCategory>
{
    public void Configure(EntityTypeBuilder<clsCategory> builder)
    {
        builder.HasIndex(x => new { x.Name, x.ParentId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}