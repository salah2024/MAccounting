using Accounting.Application.Services.DocumentSection.CostCenter.Commands.ChangeParentOfCostCenter;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.CostCenter.Commands.ChangeParentOfCostCenter;

public interface IChangeParentOfCostCenterService
{
    ResultDto changeParentOfCostCenterService(RequestChangeParentOfCostCenterDto request);
}