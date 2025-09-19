using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorType;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorType;

public interface IGetSellFactorTypeService
{
    ResultDto<List<ResultGetSellFactorTypeDto>> GetSellFactorType();
}