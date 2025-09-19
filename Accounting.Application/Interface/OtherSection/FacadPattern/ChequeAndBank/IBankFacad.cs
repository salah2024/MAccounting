using Accounting.Application.Interface.BankAndChequeSection.Bank.Commands.DeleteBank;
using Accounting.Application.Interface.BankAndChequeSection.Bank.Commands.InsertNewBank;
using Accounting.Application.Interface.BankAndChequeSection.Bank.Commands.UpdateBank;
using Accounting.Application.Interface.BankAndChequeSection.Bank.Queries.GetAllBank;
using Accounting.Application.Interface.BankAndChequeSection.Bank.Queries.GetBankBranchesWithId;
using Accounting.Application.Interface.BankAndChequeSection.Bank.Queries.GetBankWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;

public interface IBankFacad
{
    IInsertNewBankService insertNewBankService { get; }
    IGetAllBankService getAllBanksService { get; }
    IUpdateBankService updateBankService { get; }
    IDeleteBankService deleteBankService { get; }
    IGetBankWithIdService getBankWithIdService { get; }
    IGetBankBranchesWithIdService getBankBranchesWithIdService { get; }
}