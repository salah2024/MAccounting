using Accounting.Application.Services.RouteSection.AreaTranslate.Commands.InsertAreaTranslate;
using Accounting.Application.Services.RouteSection.AreaTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.AreaTranslate.Commands.InsertAreaTranslate;

public interface IInsertAreaTranslateService
{
    ResultDto<ResultInsertAreaTranslateDto> InsertAreaTranslate(NewAreaTranslateFrm reqFrm);
}