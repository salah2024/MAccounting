using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetBanksForSellFactorCheques;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetBanksForSellFactorCheques;

public interface IGetBanksForSellFactorChequesService
{
    Task<ResultDto<List<ResultGetAllBankForSellFactorChequesDto>>> GetBanksForSellFactorCheques();
}