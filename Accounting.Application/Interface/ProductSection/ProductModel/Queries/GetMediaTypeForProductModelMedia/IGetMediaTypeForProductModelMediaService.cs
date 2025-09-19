using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetMediaTypeForProductModelMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetMediaTypeForProductModelMedia;

public interface IGetMediaTypeForProductModelMediaService
{
    ResultDto<List<ResultMediaTypeForProductModelMediaDto>> GetMediaTypeForProductModelMedia();
}