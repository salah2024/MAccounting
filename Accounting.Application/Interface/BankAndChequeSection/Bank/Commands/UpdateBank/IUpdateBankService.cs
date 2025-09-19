using Accounting.Application.Services.BankAndChequeSection.Bank.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.Bank.Commands.UpdateBank;

public interface IUpdateBankService
{
    ResultDto UpdateBank(UpdateBankFrm request);
}