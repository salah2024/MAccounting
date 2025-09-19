using Accounting.Application.Services.BankAndChequeSection.BankAccount.Commands.DeleteBankAccount;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BankAccount.Commands.DeleteBankAccount;

public interface IDeleteBankAccountService
{
    ResultDto DeleteBankAccount(RequestDeleteBankAccountDto request);
}