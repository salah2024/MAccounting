using Accounting.Application.Services.RouteSection.ProvinceCity.Commands.ChangeProvinceCityPriority;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.ChangeProvinceCityPriority;

public interface IChangeProvinceCityPriorityService
{
    ResultDto ChangeProvinceCityPriority(RequestProvinceCityChangePriorityDto Request);

}