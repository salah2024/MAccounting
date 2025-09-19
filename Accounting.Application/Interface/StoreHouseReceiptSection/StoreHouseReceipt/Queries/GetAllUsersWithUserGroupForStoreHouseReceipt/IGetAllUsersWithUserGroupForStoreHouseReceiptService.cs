using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllUsersWithUserGroupForStoreHouseReceipt;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllUsersWithUserGroupForStoreHouseReceipt;



public interface IGetAllUsersWithUserGroupForStoreHouseReceiptService
{
    ResultDto<List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto>>
        GetAllUsersWithUserGroupForStoreHouseReceipt();
}