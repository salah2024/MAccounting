using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Commands.InsertNewBankAccount;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Commands.UpdateBankAccount;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAccountTypeForInsertBankAccount;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAllBankAccount;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAllBankForComboInBankAccount;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetAllBranchBankWithBankIdForComboInBankAccount;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetBankAccountWithId;
using Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetBankBranchesWithBankId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;

public interface IBankAccountFacad
{
    IGetAccountTypeForInsertBankAccountService getAccountTypeForInsertBankAccountService { get; }
    IInsertNewBankAccountService insertNewBankAccountService { get; }
    IGetBankBranchesWithBankIdService getBankBranchesWithBankIdService { get;}
    IUpdateBankAccountService updateBankAccountService { get; }
    IGetAllBankAccountService getAllBankAccountService { get; }
    IGetBankAccountWithIdService getBankAccountWithIdService { get; }
    IGetAllBankForComboInBankAccountService getAllBankForComboInBankAccountService { get; }
    IGetAllBranchBankWithBankIdForComboInBankAccountService getAllBranchBankWithBankIdForComboInBankAccountService { get; }
}