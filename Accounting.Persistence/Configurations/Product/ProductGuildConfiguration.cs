using Accounting.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Product;

public class ProductGuildConfiguration : IEntityTypeConfiguration<clsProductGuild>
{
    public void Configure(EntityTypeBuilder<clsProductGuild> builder)
    {
        builder.HasIndex(x => new { x.ProductId, x.GuildId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}