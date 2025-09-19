using Accounting.Application.Services.ProductSection.Property.Queries.GetAllSubPropertyForProperty;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.Property.Queries.GetAllSubPropertyForProperty;

public interface IGetAllSubPropertyForPropertyService
{
    ResultDto<List<ResultGetAllSubPropertyForPropertyDto>> GetAllSubPropertyForProperty();
}