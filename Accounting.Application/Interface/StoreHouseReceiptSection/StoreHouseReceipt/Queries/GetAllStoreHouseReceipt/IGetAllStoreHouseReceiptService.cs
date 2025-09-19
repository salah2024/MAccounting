using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;

public interface IGetAllStoreHouseReceiptService
{
    Task<ResultDto<List<ResultGetAllStoreHouseReceiptDto>>> GetAllStoreHouseReceipt(RequestGetAllStoreHouseReceiptDto Request);
}