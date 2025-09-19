using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetCostCenterForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetCostCenterForDetails;

public interface IGetCostCenterForDetailsService
{
    ResultDto<ResultCostCenterForDetailsDto> GeCostCenterForDetails(RequestCostCenterForDetailsDto Request);
}