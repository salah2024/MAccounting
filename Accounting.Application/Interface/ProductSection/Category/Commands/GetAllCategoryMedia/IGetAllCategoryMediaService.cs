using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoryMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Commands.GetAllCategoryMedia;

public interface IGetAllCategoryMediaService
{
    ResultDto<List<ResultGetAllCategoryMediaDto>> GetAllCategoryMedia(RequestGetAllCategoryMediaDto request);
}