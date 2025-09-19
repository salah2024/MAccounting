using Accounting.Common.Dto;
using Accounting.Application.Services.RouteSection.RouteTranslate.Forms;

namespace Accounting.Application.Interface.RouteSection.RouteTranslate.Commands.UpdateRouteTranslate;

public interface IUpdateRouteTranslateService
{
    ResultDto UpdateRouteTranslate(UpdateRouteTranslateFrm reqFrm);
}