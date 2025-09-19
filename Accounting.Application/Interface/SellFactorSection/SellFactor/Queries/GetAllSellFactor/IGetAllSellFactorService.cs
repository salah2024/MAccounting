using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllSellFactor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllSellFactor;

public interface IGetAllSellFactorService
{
    ResultDto<List<ResultGetAllSellFactorDto>> GetAllSellFactor(RequestGetAllSellFactorDto Request);
}