using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithId;



public interface IGetStoreHouseReceiptWithIdService
{
    ResultDto<ResultStoreHouseReceiptWithIdDto> GetStoreHouseReceiptWithId(RequestStoreHouseReceiptWithIdDto Request);
}