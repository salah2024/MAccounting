using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptConfirm.Commands.ConfirmStoreHouseReceipt;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptConfirm.Commands;

public interface IConfirmStoreHouseReceiptService
{
    ResultDto ConfirmStoreHouseReceipt(RequestConfirmStoreHouseReceiptDto reqFrm);
}