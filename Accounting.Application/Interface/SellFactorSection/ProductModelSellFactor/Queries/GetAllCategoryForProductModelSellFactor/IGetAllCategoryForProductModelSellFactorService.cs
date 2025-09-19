using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryForProductModelSellFactor;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryForProductModelSellFactor;



public interface IGetAllCategoryForProductModelSellFactorService
{
    ResultDto<List<ResultGetAllCategoryForProductModelSellFactorDto>> GetAllCategoryForProductModelSellFactor();
}