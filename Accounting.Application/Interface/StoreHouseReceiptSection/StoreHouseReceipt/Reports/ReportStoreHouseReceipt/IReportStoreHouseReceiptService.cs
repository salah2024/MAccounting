using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;

public interface IReportStoreHouseReceiptService
{
    ResultDto<ReportStoreHouseReceiptDto> GetStoreHouseReceipt(RequestReportStoreHouseReceiptDto Request);
}
