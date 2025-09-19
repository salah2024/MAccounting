using Accounting.Application.Services.ProductSection.Product.Commands.InsertNewProduct;
using Accounting.Application.Services.ProductSection.Product.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Commands.InsertNewProduct;

public interface IInsertNewProductService
{
    Task<ResultDto<ResultInsertNewProductDto>> InsertNewProduct(NewProductFrm request);
}