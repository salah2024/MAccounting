using Accounting.Common.Dto;
using Accounting.Application.Services.RouteSection.RouteTranslate.Queries.GetAllRouteTranslate;

namespace Accounting.Application.Interface.RouteSection.RouteTranslate.Queries.GetAllRouteTranslate;

public interface IGetAllRouteTranslateService
{
    ResultDto<List<ResultGetAllRouteTranslateDto>> GetAllRouteTranslates(RequestGetAllRouteTranslateDto reqFrm);
}