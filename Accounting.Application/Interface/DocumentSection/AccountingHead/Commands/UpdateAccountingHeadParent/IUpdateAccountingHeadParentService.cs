using Accounting.Application.Services.DocumentSection.AccountingHead.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Commands.UpdateAccountingHeadParent;

public interface IUpdateAccountingHeadParentService
{
    public ResultDto UpdateAccountingHeadParent(UpdateAccountingHeadParentFrm reqFrm);
}