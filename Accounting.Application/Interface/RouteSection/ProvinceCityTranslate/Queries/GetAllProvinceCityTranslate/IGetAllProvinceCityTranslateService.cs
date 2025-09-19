using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Queries.GetAllProvinceCityTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Queries.GetAllProvinceCityTranslate;

public interface IGetAllProvinceCityTranslateService
{
    ResultDto<List<ResultGetAllProvinceCityTranslateDto>> GetAllProvinceCityTranslates(RequestGetAllProvinceCityTranslateDto reqFrm);
}