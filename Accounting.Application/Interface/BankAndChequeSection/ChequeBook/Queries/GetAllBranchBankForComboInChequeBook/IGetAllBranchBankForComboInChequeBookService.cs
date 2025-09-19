using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllBranchBankForComboInChequeBook;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllBranchBankForComboInChequeBook;

public interface IGetAllBranchBankForComboInChequeBookService
{
    ResultDto<List<ResultGetAllBranchBankForComboInChequeBookDto>> GetAllBranchBankForComboInChequeBook(
        RequestGetAllBranchBankForComboInChequeBookDto request);
}