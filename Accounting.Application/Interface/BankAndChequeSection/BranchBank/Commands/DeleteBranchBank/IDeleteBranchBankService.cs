using Accounting.Application.Services.BankAndChequeSection.BranchBank.Commands.DeleteBranchBank;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BranchBank.Commands.DeleteBranchBank;

public interface IDeleteBranchBankService
{
    ResultDto DeleteBranchBank(RequestDeleteBranchBankDto request);
}