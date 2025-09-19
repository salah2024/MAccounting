using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Commands.DeleteBranchBank;
using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Commands.InsertNewBranchBank;
using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Commands.UpdateBranchBank;
using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Queries.GetAllBankForInsertBranchBank;
using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Queries.GetAllBranchBankWithBankId;
using Accounting.Application.Interface.BankAndChequeSection.BranchBank.Queries.GetBranchBankWithId;


namespace Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;

public interface IBranchBankFacad
{
    IGetAllBankForInsertBranchBankService getAllBankForInsertBranchBankService { get; }

    IInsertNewBranchBankService insertNewBranchBankService { get; }

    IUpdateBranchBankService updateBranchBankService { get; }

    IDeleteBranchBankService deleteBranchBankService { get; }

    IGetBranchBankWithIdService getBranchBankWithIdService { get; }

    IGetAllBranchBankWithBankIdService getAllBranchBankWithBankIdService { get;}

        

};