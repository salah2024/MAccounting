using Accounting.Application.Interface.BankAndChequeSection.ChequePaper.Commands.UpdateChequePaper;
using Accounting.Application.Interface.BankAndChequeSection.ChequePaper.Queries.GetAllChequePaperWithChequeBookId;
using Accounting.Application.Interface.BankAndChequeSection.ChequePaper.Queries.GetAllStatusChequeForUpdateChequePaper;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;

public interface IChequePaperFacad
{
    IGetAllChequePaperWithChequeBookIdService getAllChequePaperWithChequeBookIdService { get; }
    IUpdateChequePaperService updateChequePaperService { get; }
    IGetAllStatusChequeForUpdateChequePaperService getAllStatusChequeForUpdateChequePaperService { get; }
}