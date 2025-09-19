using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllChequeBookWithBankAccountId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllChequeBookWithBankAccountId;

public interface IGetAllChequeBookWithBankAccountIdService
{
    ResultDto<List<ResultGetAllChequeBookWithBankAccountIdDto>> GetAllChequeBookWithBankAccountId(
        RequestGetAllChequeBookWithBankAccountIdDto request);
}