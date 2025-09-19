using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllCurrencyForInsertNewSellFactor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllCurrencyForInsertNewSellFactor;

public interface IGetAllCurrencyForInsertNewSellFactorService
{
    ResultDto<List<ResultGetAllCurrencyForInsertNewSellFactorDto>> GetAllCurrencyForInsertNewSellFactor();
}