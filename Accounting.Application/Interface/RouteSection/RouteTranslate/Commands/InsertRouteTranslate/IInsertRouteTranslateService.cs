using Accounting.Application.Services.RouteSection.RouteTranslate.Commands.InsertRouteTranslate;
using Accounting.Application.Services.RouteSection.RouteTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.RouteTranslate.Commands.InsertRouteTranslate;

public interface IInsertRouteTranslateService
{
    ResultDto<ResultInsertRouteTranslateDto> InsertRouteTranslate(NewRouteTranslateFrm reqFrm);
}