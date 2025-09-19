using Accounting.Application.Services.RouteSection.ProvinceCity.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.UpdateProvinceCity;

public interface IUpdateProvinceCityService
{
    ResultDto UpdateProvinceCity(UpdateProvinceCityFrm Request);
}