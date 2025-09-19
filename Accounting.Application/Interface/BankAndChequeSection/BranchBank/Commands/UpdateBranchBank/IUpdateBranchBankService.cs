using Accounting.Application.Services.BankAndChequeSection.BranchBank.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BranchBank.Commands.UpdateBranchBank;

public interface IUpdateBranchBankService
{
    ResultDto UpdateBranchBank(UpdateBranchBankFrm request);
}