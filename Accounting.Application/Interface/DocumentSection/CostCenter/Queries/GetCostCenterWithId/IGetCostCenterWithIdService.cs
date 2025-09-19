using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetCostCenterWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetCostCenterWithId;

public interface IGetCostCenterWithIdService
{
    ResultDto<ResultCostCenterDto> GetCostCenterWithId(RequestCostCenterDto Request);
}