using Accounting.Application.Services.ProductSection.Brand.Commands.DeleteBrandMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Brand.Commands.DeleteBrandMedia;

public interface IDeleteBrandMediaService
{
    ResultDto DeleteBrandMedia(RequestDeleteBrandMediaDto request);
}