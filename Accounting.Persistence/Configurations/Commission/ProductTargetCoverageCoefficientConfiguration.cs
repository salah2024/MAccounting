using Accounting.Domain.Entities.Commission;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Commission;

public class ProductTargetCoverageCoefficientConfiguration : IEntityTypeConfiguration<clsProductTargetCoverageCoefficient>
{
    public void Configure(EntityTypeBuilder<clsProductTargetCoverageCoefficient> builder)
    {
        builder.HasMany(x => x.ProductTargetCoverageCoefficientHistories)
            .WithOne(x => x.ProductTargetCoverageCoefficient)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
