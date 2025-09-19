using Accounting.Application.Services.ProductSection.Product.Commands.DeleteProductMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Commands.DeleteProductMedia;

public interface IDeleteProductMediaService
{
    ResultDto DeleteProductMedia(RequestDeleteProductMediaDto request);
}