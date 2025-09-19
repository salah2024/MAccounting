using Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetBranchBankWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BranchBank.Queries.GetBranchBankWithId;

public interface IGetBranchBankWithIdService
{
    ResultDto<ResultGetBranchBankWithIdDto> GetBranchBankWithId(RequestGetBranchBankWithIdDto  request);
}