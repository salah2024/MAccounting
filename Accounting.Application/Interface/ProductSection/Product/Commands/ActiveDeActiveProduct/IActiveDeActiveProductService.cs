using Accounting.Application.Services.ProductSection.Product.Commands.ActiveDeActiveProduct;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Commands.ActiveDeActiveProduct;

public interface IActiveDeActiveProductService
{
    ResultDto ActiveDeActiveProduct(ActiveDeActiveProductDto request);
}