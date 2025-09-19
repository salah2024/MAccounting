using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Commands.UpdateAccountingHeadRole;

public interface IUpdateAccountingHeadRoleService
{
    ResultDto UpdateAccountingHeadRole(UpdateAccountingHeadRoleFrm reqFrm);
}