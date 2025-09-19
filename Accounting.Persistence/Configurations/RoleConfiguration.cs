using Accounting.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<clsRole>
{
    public void Configure(EntityTypeBuilder<clsRole> builder)
    {
        builder.ToTable("tblRole");
    }
}