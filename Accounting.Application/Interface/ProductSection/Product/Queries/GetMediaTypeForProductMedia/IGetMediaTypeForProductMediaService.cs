using Accounting.Application.Services.ProductSection.Product.Queries.GetMediaTypeForProductMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Product.Queries.GetMediaTypeForProductMedia;

public interface IGetMediaTypeForProductMediaService
{
    ResultDto<List<ResultMediaTypeForProductMediaDto>> GetMediaTypeForProductMedia();
}