using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Commands.DeleteAccountingHeadRole;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Commands.InsertNewAccountingHeadRole;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Commands.UpdateAccountingHeadRole;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleForDetails;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleForUpdate;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleWithId;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRole.Queries.GetAllAccountingHeadRole;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRoleDate.Commands.DeleteAccountingHeadRoleDate;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRoleDate.Commands.InsertNewAccountingHeadRoleDate;
using Accounting.Application.Interface.DocumentSection.AccountingHeadRoleDate.Commands.UpdateAccountingHeadRoleDate;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.AccountingHead;

public interface IAccountingHeadRole
{
    IInsertNewAccountingHeadRoleService InsertNewAccountingHeadRoleService { get; }
    IUpdateAccountingHeadRoleService UpdateAccountingHeadRoleService { get; }
    IDeleteAccountingHeadRoleService DeleteAccountingHeadRoleService { get; }
    IGetAllAccountingHeadRoleService GetAllAccountingHeadRoleService { get; }
    IGetAccountingHeadRoleWithIdService GetAccountingHeadRoleWithIdService { get; }
    IGetAccountingHeadRoleForUpdateService GetAccountingHeadRoleForUpdateService { get; }
    IGetAccountingHeadRoleForDetailsService GetAccountingHeadRoleForDetailsService { get; }
    IInsertNewAccountingHeadRoleDateService InsertNewAccountingHeadRoleDateService { get; }
    IUpdateAccountingHeadRoleDateService UpdateAccountingHeadRoleDateService { get; }
    IDeleteAccountingHeadRoleDateService DeleteAccountingHeadRoleDateService { get; }
}