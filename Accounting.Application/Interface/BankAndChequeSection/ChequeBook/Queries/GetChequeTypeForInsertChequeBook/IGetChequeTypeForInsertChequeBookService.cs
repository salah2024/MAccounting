using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetChequeTypeForInsertChequeBook;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetChequeTypeForInsertChequeBook;

public interface IGetChequeTypeForInsertChequeBookService
{
    ResultDto<List<ResultGetChequeTypeForInsertChequeBookDto>> GetChequeTypeForInsertChequeBook();
}