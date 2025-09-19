using Accounting.Application.Services.BankAndChequeSection.BankAccount.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BankAccount.Commands.UpdateBankAccount;

public interface IUpdateBankAccountService
{
    ResultDto UpdateBankAccount(UpdateBankAccountFrm request);
}