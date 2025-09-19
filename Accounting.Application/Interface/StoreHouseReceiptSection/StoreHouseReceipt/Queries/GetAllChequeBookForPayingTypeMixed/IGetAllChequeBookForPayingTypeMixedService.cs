using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllChequeBookForPayingTypeMixed;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllChequeBookForPayingTypeMixed;



public interface IGetAllChequeBookForPayingTypeMixedService
{
    ResultDto<List<ResultGetAllChequeBookForPayingTypeMixedDto>> GetAllChequeBookForPayingTypeMixed();
}