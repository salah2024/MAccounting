using Accounting.Common.Dto;
using Accounting.Application.Services.RouteSection.RouteTranslate.Queries.GetRouteTranslateWithId;

namespace Accounting.Application.Interface.RouteSection.RouteTranslate.Queries.GetRouteTranslateWithId;

public interface IGetRouteTranslateWithIdService
{
    ResultDto<ResultGetRouteTranslateWithIdDto> GetRouteTranslateWithId(RequestGetRouteTranslateWithIdDto reqFrm);
}