using Accounting.Application.Services.DocumentSection.Reports.AllBooks.Queries.GetAccountingHeadForComboInReportsAllBook;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.Reports.AllBooks.Queries.GetAccountingHeadForComboInReportsAllBook;

public interface IGetAccountingHeadForComboInReportsAllBookService
{
    ResultDto<List<ResultGetAccountingHeadForComboInReportsAllBookDto>> GetAccountingHeadForComboInReportsAllBook();
}
