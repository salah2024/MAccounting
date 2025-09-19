using Accounting.Application.Services.RouteSection.ProvinceCity.Commands.InsertNewProvinceCity;
using Accounting.Application.Services.RouteSection.ProvinceCity.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.InsertProvinceCity;

public interface IInsertNewProvinceCityService
{
    Task<ResultDto<ResultInsertNewProvinceCityDto>> ExecuteAsync(NewProvinceCityFrm reqFrm);
}