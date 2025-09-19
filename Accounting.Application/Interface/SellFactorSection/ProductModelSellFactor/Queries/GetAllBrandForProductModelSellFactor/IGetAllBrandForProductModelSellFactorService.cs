using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllBrandForProductModelSellFactor;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllBrandForProductModelSellFactor;



public interface IGetAllBrandForProductModelSellFactorService
{
    ResultDto<List<ResultBrandForProductModelSellFactorDto>> GetAllBrandForProductModelSellFactor();
}