using Accounting.Application.Services.ProductSection.Product.Commands.DeleteProduct;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Commands.DeleteProduct;

public interface IDeleteProductService
{
    Task<ResultDto> DeleteProduct(RequestDeleteProductDto request);
}