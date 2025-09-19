using Accounting.Application.Services.BankAndChequeSection.BankAccount.Commands.InsertNewBankAccount;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BankAccount.Commands.InsertNewBankAccount;

public interface IInsertNewBankAccountService
{
    ResultDto<ResultInsertNewBankAccountDto> InsertNewBankAccount(NewBankAccountFrm request);
}