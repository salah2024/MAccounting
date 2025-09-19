using Accounting.Domain.Entities.Guilds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.Guilds;

public class CustomerPlaceInfoGuildConfiguration : IEntityTypeConfiguration<clsCustomerPlaceInfoGuild>
{
    public void Configure(EntityTypeBuilder<clsCustomerPlaceInfoGuild> builder)
    {
        builder.HasIndex(x => x.CustomerPlaceInfoId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}