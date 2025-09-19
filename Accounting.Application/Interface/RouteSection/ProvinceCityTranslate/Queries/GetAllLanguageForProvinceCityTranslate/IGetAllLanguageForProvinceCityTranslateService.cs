using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Queries.GetAllLanguageForProvinceCityTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Queries.GetAllLanguageForProvinceCityTranslate;



public interface IGetAllLanguageForProvinceCityTranslateService
{
    ResultDto<List<ResultGetAllLanguageForProvinceCityTranslateDto>> GetAllLanguageForProvinceCityTranslate();
}