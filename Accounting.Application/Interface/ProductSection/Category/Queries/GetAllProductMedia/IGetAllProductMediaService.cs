using Accounting.Application.Services.ProductSection.Product.Queries.GetAllProductMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Category.Queries.GetAllProductMedia;

public interface IGetAllProductMediaService
{
    ResultDto<List<ResultGetAllProductMediaDto>> GetAllProductMedia(RequestGetAllProductMediaDto request);
}