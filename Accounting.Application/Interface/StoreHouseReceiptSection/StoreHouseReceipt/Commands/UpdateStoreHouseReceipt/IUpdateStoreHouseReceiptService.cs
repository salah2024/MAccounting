using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.UpdateStoreHouseReceipt;

public interface IUpdateStoreHouseReceiptService
{
    ResultDto UpdateStoreHouseReceipt(UpdateStoreHouseReceiptFrm reqFrm,bool IsTemp);
}