using Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.GetDailyBooks;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.Reports.DailyBooks.Queries.GetDailyBooks;

public interface IGetDailyBooksService
{
    ResultDto<ResultGetDailyBooksDto> GetDailyBooks(RequestGetDailyBooksDto Request);
}
