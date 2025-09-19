using Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetAllBank;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.Bank.Queries.GetAllBank;

public interface IGetAllBankService
{
    ResultDto<List<ResultGetAllBankDto>> GetAllBanks(RequestGetAllBankDto request);
}