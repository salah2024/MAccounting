using Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetAllBankForInsertBranchBank;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BranchBank.Queries.GetAllBankForInsertBranchBank;

public interface IGetAllBankForInsertBranchBankService
{
    ResultDto<List<ResultGetAllBankForInsertBranchBankDto>> GetAllBankForInsertBranchBank();
}