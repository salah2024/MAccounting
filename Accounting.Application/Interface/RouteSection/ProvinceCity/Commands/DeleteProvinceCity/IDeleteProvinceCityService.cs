using Accounting.Application.Services.RouteSection.ProvinceCity.Commands.DeleteProvinceCity;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.DeleteProvinceCity;

public interface IDeleteProvinceCityService
{
    ResultDto DeleteProvinceCity(RequestDeleteProvinceCityDto Request);
}