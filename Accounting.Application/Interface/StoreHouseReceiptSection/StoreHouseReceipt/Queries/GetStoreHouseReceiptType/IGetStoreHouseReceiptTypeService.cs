using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptType;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptType;

public interface IGetStoreHouseReceiptTypeService
{
    ResultDto<List<ResultGetStorehouseReceiptTypeDto>> GetStoreHouseReceiptType(ResultGetTokenDto resultGetTokenDto);
}