using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllBankForComboInChequeBook;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllBankForComboInChequeBook;

public interface IGetAllBankForComboInChequeBookService
{
    ResultDto<List<ResultGetAllBankForComboInChequeBookDto>> GetAllBankForComboInChequeBook();
}