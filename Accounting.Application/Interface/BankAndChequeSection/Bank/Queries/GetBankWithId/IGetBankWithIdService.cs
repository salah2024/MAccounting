using Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetBankWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.Bank.Queries.GetBankWithId;

public interface IGetBankWithIdService
{

    ResultDto<ResultGetBankWithIdDto> GetBankWithId(RequestGetBankWithIdDto request);
}