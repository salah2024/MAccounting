using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Distribute;

public class OutgoingRemittanceConfiguration : IEntityTypeConfiguration<clsOutgoingRemittance>
{
    public void Configure(EntityTypeBuilder<clsOutgoingRemittance> builder)
    {
        builder.HasOne(x => x.Driver)
            .WithMany(x => x.OutgoingRemittanceDrivers)
            .OnDelete(DeleteBehavior.NoAction);
    }
}