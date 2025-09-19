using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Queries.GetAllSubPropertyTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Queries.GetAllSubPropertyTranslate;

public interface IGetAllSubPropertyTranslateService
{
    ResultDto<List<ResultGetAllSubPropertyTranslateDto>> GetAllSubPropertyTranslate(RequestGetAllSubPropertyTranslateDto Request);
}