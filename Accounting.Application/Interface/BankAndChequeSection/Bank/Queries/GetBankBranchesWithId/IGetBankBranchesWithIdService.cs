using Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetBankBranchesWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.Bank.Queries.GetBankBranchesWithId;

public interface IGetBankBranchesWithIdService
{
    ResultDto<ResultGetBankBranchesWithIdDto> GetBankBranchesWithId(RequestGetBankBranchesWithIdDto request);
}