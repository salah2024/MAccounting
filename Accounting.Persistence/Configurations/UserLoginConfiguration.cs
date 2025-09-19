using Accounting.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations;

public class UserLoginConfiguration : IEntityTypeConfiguration<UserLogin>
{
    public void Configure(EntityTypeBuilder<UserLogin> builder)
    {
        builder.HasOne(userLogin => userLogin.User)
            .WithMany(userLogin => userLogin.UserLogins)
            .HasForeignKey(userClaim => userClaim.UserId);

        builder.HasKey(x => new { x.ProviderKey, x.LoginProvider });

        builder.ToTable("tblUserLogin");
    }
}
