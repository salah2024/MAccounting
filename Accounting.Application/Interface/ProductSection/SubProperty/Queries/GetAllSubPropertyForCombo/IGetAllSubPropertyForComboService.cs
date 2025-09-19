using Accounting.Application.Services.ProductSection.SubProperty.Queries.GetAllSubPropertyForCombo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetAllSubPropertyForCombo;

public interface IGetAllSubPropertyForComboService
{
    ResultDto<List<ResultGetAllSubPropertyForComboDto>> GetAllSubPropertyForCombo(RequestGetAllSubPropertyForComboDto request);
}