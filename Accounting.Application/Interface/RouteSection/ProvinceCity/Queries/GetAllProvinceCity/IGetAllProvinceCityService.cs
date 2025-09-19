using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllProvinceCity;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllProvinceCity;

public interface IGetAllProvinceCityService
{
    ResultDto<List<ResultAllProvinceCityDto>> GetAllProvinceCity(RequestAllProvinceCityDto Request, ResultGetTokenDto resultGetTokenDto);
}