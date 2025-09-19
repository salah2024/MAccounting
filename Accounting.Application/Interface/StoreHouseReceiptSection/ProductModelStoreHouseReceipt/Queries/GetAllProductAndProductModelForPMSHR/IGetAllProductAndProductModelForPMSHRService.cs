using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductAndProductModelForPMSHR;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductAndProductModelForPMSHR;

public interface IGetAllProductAndProductModelForPMSHRService
{
    ResultDto<List<ResultGetAllProductAndProductModelForPMSHRDto>> 
        GetAllProductAndProductModelList(RequestGetAllProductAndProductModelForPMSHRDto Request);
}