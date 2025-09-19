using Accounting.Application.Services.ProductSection.SubProperty.Queries.GetAllSubProperty;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetAllSubProperty;

public interface IGetAllSubPropertyService
{
    ResultDto<List<ResultGetAllSubPropertiesDto>> GetAllSubProperty(RequestGetAllSubPropertiesDto Request);
}