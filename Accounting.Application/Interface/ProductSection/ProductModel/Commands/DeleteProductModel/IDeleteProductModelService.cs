using Accounting.Application.Services.ProductSection.ProductModel.Commands.DeleteProductModel;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModel.Commands.DeleteProductModel;

public interface IDeleteProductModelService
{
    ResultDto DeleteProductModel(RequestDeleteProductModelDto request);
}