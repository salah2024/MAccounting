using Accounting.Application.Services.DocumentSection.CostCenter.Commands.DeleteCostCenter;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.CostCenter.Commands.DeleteCostCenter;

public interface IDeleteCostCenterService
{
    ResultDto DeleteCostCenter(RequestDeleteCostCenterDto request);
}