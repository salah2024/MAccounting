using Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHeadCostCenter.Commands.UpdateAccountingHeadCostCenter;



public interface IUpdateAccountingHeadCostCenterService
{
    ResultDto UpdateAccountingHeadCostCenter(UpdateAccountingHeadCostCenterFrm request);
}