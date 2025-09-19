using Accounting.Application.Services.BankAndChequeSection.BranchBank.Commands.InsertNewBranchBank;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BranchBank.Commands.InsertNewBranchBank;

public interface IInsertNewBranchBankService
{
    ResultDto<ResultInsertNewBranchBankDto> InsertNewBranchBank(NewBranchBankFrm request);
}