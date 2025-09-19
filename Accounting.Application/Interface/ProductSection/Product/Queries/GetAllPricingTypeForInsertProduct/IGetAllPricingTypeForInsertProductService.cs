using Accounting.Application.Services.StorehouseSection.Product.Queries.GetAllPricingTypeForInsertProduct;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Queries.GetAllPricingTypeForInsertProduct;

public interface IGetAllPricingTypeForInsertProductService
{
    ResultDto<List<ResultGetAllPricingTypeForInsertProductDto>> GetAllPricingTypeForInsertProduct();
}