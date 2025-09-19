using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductForPMSHR;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductForPMSHR;



public interface IGetAllProductForPMSHRService
{
    ResultDto<List<ResultGetAllProductForPMSHRDto>> GetAllProductList(RequestGetAllProductForPMSHRDto Request);
}