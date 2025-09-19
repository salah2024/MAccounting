using Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetProvinceCityWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetProvinceCityWithId;

public interface IGetProvinceCityWithIdService
{
    ResultDto<ResultProvinceCityDto> GetProvinceCityWithId(RequestProvinceCityDto Request, ResultGetTokenDto resultGetTokenDto);

}