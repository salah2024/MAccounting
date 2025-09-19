using Accounting.Application.Services.DocumentSection.CostCenter.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.CostCenter.Commands.UpdateCostCenter;

public interface IUpdateCostCenterService
{
    ResultDto UpdateCostCenter(UpdateCostCenterFrm reqFrm);
}