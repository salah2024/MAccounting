using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.ViewProvinceCityDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.ViewProvinceCityDetails;

public interface IViewProvinceCityDetailsService
{
    ResultDto<ResultProvinceCityForDetailsDto> ViewProvinceCityDetails(RequestProvinceCityForDetailsDto Request);
}