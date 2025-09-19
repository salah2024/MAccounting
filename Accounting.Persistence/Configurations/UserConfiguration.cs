using Accounting.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<clsUserInfo>
{
    public void Configure(EntityTypeBuilder<clsUserInfo> builder)
    {
        builder
            .HasIndex(x => x.NormalizedEmail)
            .IsUnique();

        //builder.HasIndex(x => new { x.PhoneNumber, x.IsDeleted })
        //    .IsUnique()
        //    .HasFilter("[IsDeleted] = 0 and [PhoneNumber] is not null");

        builder.ToTable("tblUserInfo");
    }
}
