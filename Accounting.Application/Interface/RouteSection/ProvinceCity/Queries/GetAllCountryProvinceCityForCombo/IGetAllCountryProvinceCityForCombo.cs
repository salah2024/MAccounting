using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllCountryProvinceCityForCombo;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllCountryProvinceCityForCombo;

public interface IGetAllCountryProvinceCityForComboService
{
    ResultDto<List<ResultAllCountryProvinceCityForComboDto>> GetAllCountryOrProvinceForCombo(RequestAllCountryProvinceCityForComboDto Request, ResultGetTokenDto resultGetTokenDto);
}