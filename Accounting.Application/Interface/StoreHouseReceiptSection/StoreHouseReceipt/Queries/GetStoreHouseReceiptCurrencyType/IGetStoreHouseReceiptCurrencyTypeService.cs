using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCurrencyType;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCurrencyType;



public interface IGetStoreHouseReceiptCurrencyTypeService
{
    ResultDto<List<ResultGetStorehouseReceiptCurrencyTypeDto>> GetStoreHouseReceiptCurrencyType();
}