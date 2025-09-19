using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Commands.DeleteAccountingHeadRole;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Commands.DeleteAccountingHeadRole;

public interface IDeleteAccountingHeadRoleService
{
    ResultDto DeleteAccountingHeadRole(RequestDeleteAccountingHeadRoleDto request);
}