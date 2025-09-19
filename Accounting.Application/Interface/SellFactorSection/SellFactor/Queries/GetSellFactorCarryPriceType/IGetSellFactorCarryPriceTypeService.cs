using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorCarryPriceType;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorCarryPriceType;

public interface IGetSellFactorCarryPriceTypeService
{
    ResultDto<List<ResultGetSellFactorCarryPriceTypeDto>> GetSellFactorCarryPriceType();
}