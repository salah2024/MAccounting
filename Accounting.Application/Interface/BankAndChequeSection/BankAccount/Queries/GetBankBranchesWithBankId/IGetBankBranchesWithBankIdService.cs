using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetBankBranchesWithBankId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetBankBranchesWithBankId;

public interface IGetBankBranchesWithBankIdService
{
    ResultDto<ResultGetBankBranchesWithBankIdDto> GetBankBranchesWithBankId(RequestGetBankBranchesWithBankIdDto request);
}