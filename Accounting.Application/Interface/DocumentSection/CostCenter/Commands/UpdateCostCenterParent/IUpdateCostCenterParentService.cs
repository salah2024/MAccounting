using Accounting.Application.Services.DocumentSection.CostCenter.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.CostCenter.Commands.UpdateCostCenterParent;

public interface IUpdateCostCenterParentService
{
    public ResultDto UpdateCostCenterParent(UpdateCostCenterParentFrm reqFrm);
}