using Accounting.Application.Services.ProductSection.ProductModel.Commands.DeleteProductModelMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModel.Commands.DeleteProductModelMedia;

public interface IDeleteProductModelMediaService
{
    ResultDto DeleteProductModelMedia(RequestDeleteProductModelMediaDto request);
}