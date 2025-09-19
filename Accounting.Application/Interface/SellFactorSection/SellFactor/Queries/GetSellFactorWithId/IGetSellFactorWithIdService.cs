using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetSellFactorWithId;

public interface IGetSellFactorWithIdService
{
    ResultDto<ResultGetSellFactorWithIdDto> GetSellFactorWithId(RequestGetSellFactorWithIdDto Request);
}