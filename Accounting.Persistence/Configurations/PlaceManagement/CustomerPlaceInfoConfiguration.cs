using Accounting.Domain.Entities.PlaceManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Persistence.Configurations.PlaceManagement;

public class CustomerPlaceInfoConfiguration : IEntityTypeConfiguration<clsCustomerPlaceInfo>
{
    public void Configure(EntityTypeBuilder<clsCustomerPlaceInfo> builder)
    {

    }
}