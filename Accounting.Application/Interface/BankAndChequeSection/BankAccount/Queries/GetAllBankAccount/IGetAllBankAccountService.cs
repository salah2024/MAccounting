using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBankAccount;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAllBankAccount;

public interface IGetAllBankAccountService
{
		
    ResultDto<List<ResultGetAllBankAccountDto>> GetAllBankAccount(RequestGetAllBankAccountDto request);
}