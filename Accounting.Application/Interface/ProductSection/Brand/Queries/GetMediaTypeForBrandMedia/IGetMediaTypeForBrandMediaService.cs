using Accounting.Application.Services.ProductSection.Brand.Queries.GetMediaTypeForBrandMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Brand.Queries.GetMediaTypeForBrandMedia;

public interface IGetMediaTypeForBrandMediaService
{
    ResultDto<List<ResultMediaTypeForBrandMediaDto>> GetMediaTypeForBrandMedia();
}