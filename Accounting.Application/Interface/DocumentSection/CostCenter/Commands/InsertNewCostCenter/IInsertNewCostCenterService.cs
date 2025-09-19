using Accounting.Application.Services.DocumentSection.CostCenter.Commands.InsertNewCostCenter;
using Accounting.Application.Services.DocumentSection.CostCenter.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.CostCenter.Commands.InsertNewCostCenter;

public interface IInsertNewCostCenterService
{
    ResultDto<ResultInsertNewCostCenterDto> InsertNewCostCenter(NewCostCenterFrm reqFrm);
}