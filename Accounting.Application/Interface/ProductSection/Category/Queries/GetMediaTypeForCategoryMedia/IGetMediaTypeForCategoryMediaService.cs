using Accounting.Application.Services.ProductSection.Category.Queries.GetMediaTypeForCategoryMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Queries.GetMediaTypeForCategoryMedia;

public interface IGetMediaTypeForCategoryMediaService
{
    ResultDto<List<ResultMediaTypeForCategoryMediaDto>> GetMediaTypeForCategoryMedia();
}