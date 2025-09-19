using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Commands.InsertNewAccountingHeadRole;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Commands.InsertNewAccountingHeadRole;

public interface IInsertNewAccountingHeadRoleService
{
    ResultDto<ResultInsertNewAccountingHeadRoleDto> InsertNewAccountingHeadRole(NewAccountingHeadRoleFrm reqFrm);
}