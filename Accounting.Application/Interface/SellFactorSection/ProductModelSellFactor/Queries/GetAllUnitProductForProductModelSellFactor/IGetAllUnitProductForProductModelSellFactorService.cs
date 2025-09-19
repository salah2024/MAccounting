using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllUnitProductForProductModelSellFactor;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllUnitProductForProductModelSellFactor;



public interface IGetAllUnitProductForProductModelSellFactorService
{
    ResultDto<List<ResultGetAllUnitProductForProductModelSellFactorDto>>
        GetAllUnitProductForProductModelSellFactor(RequestGetAllUnitProductForProductModelSellFactorDto request);
}