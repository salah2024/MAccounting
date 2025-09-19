using Accounting.Application.Services.RouteSection.Route.Queries.GetRouteWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.RouteSection.Route.Queries.GetRouteWithId;

public interface IGetRouteWithIdService
{
    ResultDto<ResultRouteDto> GetRouteWithId(RequestRouteDto Request, ResultGetTokenDto resultGetTokenDto);
}