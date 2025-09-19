using Accounting.Application.Services.BankAndChequeSection.Bank.Commands.InsertNewBank;
using Accounting.Application.Services.BankAndChequeSection.Bank.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.Bank.Commands.InsertNewBank;

public interface IInsertNewBankService
{
    ResultDto<ResultInsertNewBankDto> InsertNewBank(NewBankFrm request);
}