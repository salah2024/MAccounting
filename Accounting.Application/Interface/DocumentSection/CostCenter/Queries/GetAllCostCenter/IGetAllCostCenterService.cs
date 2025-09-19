using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetAllCostCenter;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetAllCostCenter;

public interface IGetAllCostCenterService
{
    ResultDto<List<ResultGetAllCostCenterDto>> GetAllCostCenter();
}