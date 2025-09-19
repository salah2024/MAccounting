using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllBankAccountForComboInChequeBook;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllBankAccountForComboInChequeBook;



public interface IGetAllBankAccountForComboInChequeBookService
{
    ResultDto<List<ResultGetAllBankAccountForComboInChequeBookDto>> GetAllBankAccountForComboInChequeBook(
        RequestGetAllBankAccountForComboInChequeBookDto request);
}