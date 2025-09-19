using Accounting.Application.Services.RouteSection.AreaTranslate.Commands.DeleteAreaTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.AreaTranslate.Commands.DeleteAreaTranslate;

public interface IDeleteAreaTranslateService
{
    ResultDto DeleteAreaTranslate(RequestDeleteAreaTranslateDto reqFrm);
}