using Accounting.Application.Services.SellFactorSection.SellFactor.Reports.ReportSellFactor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Reports.ReportSellFactor;

public interface IReportSellFactorService
{
    ResultDto<ResultReportGetAllSellFactorDto> GetAllSellFactor(ReportGetAllSellFactorDto Request);
}
