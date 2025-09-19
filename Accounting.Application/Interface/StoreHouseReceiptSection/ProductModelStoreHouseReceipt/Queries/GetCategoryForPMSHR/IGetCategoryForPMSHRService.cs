using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetCategoryForPMSHR;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetCategoryForPMSHR;



public interface IGetCategoryForPMSHRService
{
    ResultDto<List<ResultGetCategoryForPMSHRDto>> GetCategoryForPMSHR();
}