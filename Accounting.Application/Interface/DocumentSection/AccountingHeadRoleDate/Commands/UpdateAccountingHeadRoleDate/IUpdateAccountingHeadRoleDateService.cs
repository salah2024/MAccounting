using Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHeadRoleDate.Commands.UpdateAccountingHeadRoleDate;

public interface IUpdateAccountingHeadRoleDateService
{
    ResultDto UpdateAccountingHeadRoleDate(UpdateAccountingHeadRoleDateFrm reqFrm);
}