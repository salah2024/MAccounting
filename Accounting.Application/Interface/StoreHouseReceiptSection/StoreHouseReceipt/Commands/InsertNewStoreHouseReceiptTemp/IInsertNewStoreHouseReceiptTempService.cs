using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceiptTemp;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceiptTemp;

public interface IInsertNewStoreHouseReceiptTempService
{
    Task<ResultDto<ResultInsertNewStoreHouseReceiptTempDto>> InsertNewStoreHouseReceiptTemp();
}