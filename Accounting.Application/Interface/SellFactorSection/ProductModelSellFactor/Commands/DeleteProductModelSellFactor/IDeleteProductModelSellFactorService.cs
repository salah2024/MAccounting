using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.DeleteProductModelSellFactor;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Commands.DeleteProductModelSellFactor;



public interface IDeleteProductModelSellFactorService
{
    Task<ResultDto> DeleteProductModelSellFactor(RequestDeleteProductModelSellFactorDto request);
}