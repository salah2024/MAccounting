using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAccountTypeForInsertBankAccount;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAccountTypeForInsertBankAccount;

public interface IGetAccountTypeForInsertBankAccountService
{
    ResultDto<List<ResultGetAccountTypeForInsertBankAccountDto>> GetAccountTypeForInsertBankAccount();
}