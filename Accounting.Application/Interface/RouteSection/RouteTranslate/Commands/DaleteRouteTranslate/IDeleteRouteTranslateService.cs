using Accounting.Common.Dto;
using Accounting.Application.Services.RouteSection.RouteTranslate.Commands.DaleteRouteTranslate;

namespace Accounting.Application.Interface.RouteSection.RouteTranslate.Commands.DaleteRouteTranslate;

public interface IDeleteRouteTranslateService
{
    ResultDto DeleteRouteTranslate(RequestDeleteRouteTranslateDto reqFrm);
}