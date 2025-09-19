using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllProductModelMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllProductModelMedia;

public interface IGetAllProductModelMediaService
{
    ResultDto<List<ResultGetAllProductModelMediaDto>> GetAllProductModelMedia(RequestGetAllProductModelMediaDto request);
}