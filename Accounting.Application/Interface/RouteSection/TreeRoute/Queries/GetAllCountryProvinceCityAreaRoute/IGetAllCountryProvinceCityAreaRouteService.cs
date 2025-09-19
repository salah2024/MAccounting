using Accounting.Application.Services.RouteSection.TreeRoute.Queries.GetAllCountryProvinceCityAreaRoute;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.TreeRoute.Queries.GetAllCountryProvinceCityAreaRoute;

public interface IGetAllCountryProvinceCityAreaRouteService
{
    ResultDto<List<ResultGetAllCountryProvinceCityAreaRouteDto>> GetAllCountryProvinceCityAreaRoute();
}