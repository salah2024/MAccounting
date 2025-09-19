using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorWithDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorWithDetails;

public interface IGetSellFactorWithDetailsService
{
    ResultDto<ResultGetSellFactorWithDetailsDto> GetSellFactorWithDetails(RequestGetSellFactorWithDetailsDto Request);
}