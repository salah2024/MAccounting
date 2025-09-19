using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Commands.InsertNewChequeBook;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllBankAccountForComboInChequeBook;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllBankForComboInChequeBook;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllBranchBankForComboInChequeBook;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetAllChequeBookWithBankAccountId;
using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Queries.GetChequeTypeForInsertChequeBook;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;

public interface IChequeBookFacad
{
    IGetChequeTypeForInsertChequeBookService GetChequeTypeForInsertChequeBookService { get; }
    IInsertNewChequeBookService InsertNewChequeBookService { get; }
    IGetAllBankForComboInChequeBookService getAllBankForComboInChequeBookService { get; }
    IGetAllBranchBankForComboInChequeBookService getAllBranchBankForComboInChequeBookService { get; }
    IGetAllBankAccountForComboInChequeBookService getAllAccountForComboInChequeBookService { get; }
    IGetAllChequeBookWithBankAccountIdService getAllChequeBookWithBankAccountIdService { get; }
}