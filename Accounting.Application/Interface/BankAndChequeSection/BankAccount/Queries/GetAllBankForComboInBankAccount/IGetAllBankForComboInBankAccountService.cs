using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBankForComboInBankAccount;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAllBankForComboInBankAccount;

public interface IGetAllBankForComboInBankAccountService
{
    ResultDto<List<ResultGetAllBankForComboInBankAccountService>> GetAllBankForComboInBankAccount();
}