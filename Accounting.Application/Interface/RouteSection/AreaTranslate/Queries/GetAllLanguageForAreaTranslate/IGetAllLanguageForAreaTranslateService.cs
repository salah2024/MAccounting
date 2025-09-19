using Accounting.Common.Dto;
using Accounting.Application.Services.RouteSection.AreaTranslate.Queries.GetAllLanguageForAreaTranslate;

namespace Accounting.Application.Interface.RouteSection.AreaTranslate.Queries.GetAllLanguageForAreaTranslate;

public interface IGetAllLanguageForAreaTranslateService
{
    ResultDto<List<ResultGetAllLanguageForAreaTranslateDto>> GetAllLanguageForAreaTranslate();
}