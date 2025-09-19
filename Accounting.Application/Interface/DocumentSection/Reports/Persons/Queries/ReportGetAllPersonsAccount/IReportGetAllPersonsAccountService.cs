using Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.ReportGetAllPersonsAccount;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.Reports.Persons.Queries.ReportGetAllPersonsAccount;

public interface IReportGetAllPersonsAccountService
{
    ResultDto<List<ReportAllPersonsAccountDto>> ReportGetAllPersonsAccount(RequestReportAllPersonsAccountDto Request);
}
