using Accounting.Application.Services.BankAndChequeSection.Bank.Commands.DeleteBank;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.Bank.Commands.DeleteBank;

public interface IDeleteBankService
{
    ResultDto DeleteBank(RequestDeleteBankDto request);
}