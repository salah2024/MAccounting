using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBranchBankWithBankIdForComboInBankAccount;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAllBranchBankWithBankIdForComboInBankAccount;



public interface IGetAllBranchBankWithBankIdForComboInBankAccountService
{
    ResultDto<List<ResultGetAllBranchBankWithBankIdForComboInBankAccountDto>>
        GetAllBranchBankWithBankIdForComboInBankAccount(
            RequestGetAllBranchBankWithBankIdForComboInBankAccountDto request);
}