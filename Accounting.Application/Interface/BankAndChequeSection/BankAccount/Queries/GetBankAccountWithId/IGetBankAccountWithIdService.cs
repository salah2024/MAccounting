using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetBankAccountWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.BankAccount.Queries.GetBankAccountWithId;

public interface IGetBankAccountWithIdService
{
    ResultDto<ResultGetBankAccountWithIdDto> GetBankAccountWithId(RequestGetBankAccountWithIdDto request);
}