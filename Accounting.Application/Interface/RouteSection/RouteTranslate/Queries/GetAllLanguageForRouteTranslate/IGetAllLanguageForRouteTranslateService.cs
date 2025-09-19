using Accounting.Common.Dto;
using Accounting.Application.Services.RouteSection.RouteTranslate.Queries.GetAllLanguageForRouteTranslate;

namespace Accounting.Application.Interface.RouteSection.RouteTranslate.Queries.GetAllLanguageForRouteTranslate;

public interface IGetAllLanguageForRouteTranslateService
{
    ResultDto<List<ResultGetAllLanguageForRouteTranslateDto>> GetAllLanguageForRouteTranslate();
}