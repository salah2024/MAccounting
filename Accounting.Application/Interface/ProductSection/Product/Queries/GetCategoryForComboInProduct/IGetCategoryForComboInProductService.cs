using Accounting.Application.Services.ProductSection.Product.Queries.GetCategoryForComboInProduct;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Queries.GetCategoryForComboInProduct;

public interface IGetCategoryForComboInProductService
{
    ResultDto<List<ResultGetCategoryForComboInProductDto>> GetCategoryForComboInProduct();//RequestGetCategoryForComboInProductDto Request);
}