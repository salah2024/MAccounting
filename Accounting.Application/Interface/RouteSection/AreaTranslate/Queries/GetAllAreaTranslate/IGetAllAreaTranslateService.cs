using Accounting.Common.Dto;
using Accounting.Application.Services.RouteSection.AreaTranslate.Queries.GetAllAreaTranslate;

namespace Accounting.Application.Interface.RouteSection.AreaTranslate.Queries.GetAllAreaTranslate;

public interface IGetAllAreaTranslateService
{
    ResultDto<List<ResultGetAllAreaTranslateDto>> GetAllAreaTranslates(RequestGetAllAreaTranslateDto reqFrm);
}