using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCarryPriceType;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCarryPriceType;



public interface IGetStoreHouseReceiptCarryPriceTypeService
{
    ResultDto<List<ResultGetStoreHouseReceiptCarryPriceTypeDto>> GetStoreHouseReceiptCarryPriceType();
}