using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategory;
using Accounting.Application.Services.ProductSection.Product.Queries.GetAllProduct;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Queries.GetAllProduct;

public interface IGetAllProductService
{
    ResultDto<List<ResultGetAllProductDto>> GetAllProductList(RequestGetAllProductDto request);
}