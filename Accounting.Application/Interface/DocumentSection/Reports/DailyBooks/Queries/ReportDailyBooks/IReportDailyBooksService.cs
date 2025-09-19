using Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.ReportDailyBooks;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.Reports.DailyBooks.Queries.ReportDailyBooks;

public interface IReportDailyBooksService
{
    ResultDto<List<ResultDocumentDetailsForDailyBooksDto>> ReportDailyBooks(RequestReportDailyBooksDto Request);
}
