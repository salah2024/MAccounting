using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetDocTypeForStoreHouseReceipt;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetDocTypeForStoreHouseReceipt;



public interface IGetDocTypeForStoreHouseReceiptService
{
    ResultDto<List<ResultDocTypeForStoreHouseReceiptDto>> GetDocTypeForStoreHouseReceipt();
}