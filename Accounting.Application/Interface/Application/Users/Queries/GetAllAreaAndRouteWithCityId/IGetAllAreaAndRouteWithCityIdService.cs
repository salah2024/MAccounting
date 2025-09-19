using Accounting.Application.Services.Application.Users.Queries.GetAllAreaAndRouteWithCityId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Users.Queries.GetAllAreaAndRouteWithCityId;

public interface IGetAllAreaAndRouteWithCityIdService
{
    ResultDto<List<ResultGetAllAreaAndRouteWithCityIdDto>> GetAllAreaAndRouteWithCityId(
        RequestGetAllAreaAndRouteWithCityIdDto requset);
}