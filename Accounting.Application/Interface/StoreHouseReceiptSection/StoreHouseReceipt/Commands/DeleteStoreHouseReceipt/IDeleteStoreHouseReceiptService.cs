using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseReceipt;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseReceipt;

public interface IDeleteStoreHouseReceiptService
{
    Task<ResultDto> DeleteStoreHouseReceipt(RequestDeleteStoreHouseReceiptsDto request);
}