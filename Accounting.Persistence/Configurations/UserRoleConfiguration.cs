using Accounting.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<clsUserInRole>
{
    public void Configure(EntityTypeBuilder<clsUserInRole> builder)
    {
        builder.HasOne(userRole => userRole.Role)
            .WithMany(userRole => userRole.UserInRoles)
            .HasForeignKey(userRole => userRole.RoleId);

        builder.HasOne(userRole => userRole.UserInfo)
            .WithMany(userRole => userRole.UserInRoles)
            .HasForeignKey(userRole => userRole.UserId);

        builder.HasIndex(x => new { x.UserId, x.RoleId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.ToTable("tblUserInRole");
    }
}
