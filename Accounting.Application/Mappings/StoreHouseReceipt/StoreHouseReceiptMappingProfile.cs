using Accounting.Application.Services.Common.StorehouseReceiptReturnAutoDocumenting;
using AutoMapper;

namespace Accounting.Application.Mappings.StoreHouseReceipt;

public class StoreHouseReceiptMappingProfile:Profile
{
    public StoreHouseReceiptMappingProfile()
    {
        this.CreateMap<StorehouseReceiptForSHRReturnClass, NewStorehouseReceiptForSHRReturnClass>();    
    }
}
