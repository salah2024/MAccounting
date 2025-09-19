using Accounting.Application.Services.ProductSection.Category.Commands.DeleteCategoryMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Commands.DeleteCategoryMedia;

public interface IDeleteCategoryMediaService
{
    ResultDto DeleteCategoryMedia(RequestDeleteCategoryMediaDto request);
}