using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptValueType;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptValueType;



public interface IGetStoreHouseReceiptValueTypeService
{
    ResultDto<List<ResultGetStoreHouseReceiptValueTypeDto>> GetStoreHouseReceiptValueType(ResultGetTokenDto resultGetTokenDto);
}