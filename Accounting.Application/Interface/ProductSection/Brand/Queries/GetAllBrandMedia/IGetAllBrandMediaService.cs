using Accounting.Application.Services.ProductSection.Brand.Queries.GetAllBrandMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Brand.Queries.GetAllBrandMedia;

public interface IGetAllBrandMediaService
{
    ResultDto<List<ResultGetAllBrandMediaDto>> GetAllBrandMedia(RequestGetAllBrandMediaDto request);
}