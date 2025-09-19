using Accounting.Application.Services.ProductSection.Product.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Commands.UpdateProduct;

public interface IUpdateProductService
{
    Task<ResultDto> ExecuteAsync(UpdateProductFrm request);
}