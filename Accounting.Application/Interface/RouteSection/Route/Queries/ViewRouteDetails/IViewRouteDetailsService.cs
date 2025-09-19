using Accounting.Application.Services.RouteSection.Route.Queries.ViewRouteDetails;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.RouteSection.Route.Queries.ViewRouteDetails;

public interface IViewRouteDetailsService
{
    ResultDto<ResultRouteForDetailsDto> ViewRouteDetails(RequestRouteForDetailsDto Request, ResultGetTokenDto resultGetTokenDto);

}