using Accounting.Application.Interface.OtherSection.Context;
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
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Commands.DeleteAccountingHeadRole;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Commands.InsertNewAccountingHeadRole;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Commands.UpdateAccountingHeadRole;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleForDetails;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleForUpdate;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleWithId;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAllAccountingHeadRole;
using Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Commands.DeleteAccountingHeadRoleDate;
using Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Commands.InsertNewAccountingHeadRoleDate;
using Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Commands.UpdateAccountingHeadRoleDate;
using DbLogger.Core.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.AccountingHead;

namespace Accounting.Application.Services.OtherSection.FacadPattern.AccountingHead;

public class AccountingHeadRole : IAccountingHeadRole
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public AccountingHeadRole(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private IInsertNewAccountingHeadRoleService _InsertNewAccountingHeadRoleService;
    public IInsertNewAccountingHeadRoleService InsertNewAccountingHeadRoleService
    {
        get
        {
            return _InsertNewAccountingHeadRoleService = InsertNewAccountingHeadRoleService ?? new InsertNewAccountingHeadRoleService(_context, _appLogService);
        }
    }

    private IUpdateAccountingHeadRoleService _UpdateAccountingHeadRoleService;
    public IUpdateAccountingHeadRoleService UpdateAccountingHeadRoleService
    {
        get
        {
            return _UpdateAccountingHeadRoleService = UpdateAccountingHeadRoleService ?? new UpdateAccountingHeadRoleService(_context);
        }
    }

    private IDeleteAccountingHeadRoleService _DeleteAccountingHeadRoleService;
    public IDeleteAccountingHeadRoleService DeleteAccountingHeadRoleService
    {
        get
        {
            return _DeleteAccountingHeadRoleService = DeleteAccountingHeadRoleService ?? new DeleteAccountingHeadRoleService(_context);
        }
    }

    private IGetAllAccountingHeadRoleService _GetAllAccountingHeadRoleService;
    public IGetAllAccountingHeadRoleService GetAllAccountingHeadRoleService
    {
        get
        {
            return _GetAllAccountingHeadRoleService = GetAllAccountingHeadRoleService ?? new GetAllAccountingHeadRoleService(_context);
        }
    }

    private IGetAccountingHeadRoleWithIdService _GetAccountingHeadRoleWithIdService;
    public IGetAccountingHeadRoleWithIdService GetAccountingHeadRoleWithIdService
    {
        get
        {
            return _GetAccountingHeadRoleWithIdService = GetAccountingHeadRoleWithIdService ?? new GetAccountingHeadRoleWithIdService(_context);
        }
    }

    private IGetAccountingHeadRoleForUpdateService _GetAccountingHeadRoleForUpdateService;
    public IGetAccountingHeadRoleForUpdateService GetAccountingHeadRoleForUpdateService
    {
        get
        {
            return _GetAccountingHeadRoleForUpdateService = GetAccountingHeadRoleForUpdateService ?? new GetAccountingHeadRoleForUpdateService(_context);
        }
    }

    private IGetAccountingHeadRoleForDetailsService _GetAccountingHeadRoleForDetailsService;
    public IGetAccountingHeadRoleForDetailsService GetAccountingHeadRoleForDetailsService
    {
        get
        {
            return _GetAccountingHeadRoleForDetailsService = GetAccountingHeadRoleForDetailsService ?? new GetAccountingHeadRoleForDetailsService(_context);
        }
    }

    private IInsertNewAccountingHeadRoleDateService _InsertNewAccountingHeadRoleDateService;
    public IInsertNewAccountingHeadRoleDateService InsertNewAccountingHeadRoleDateService
    {
        get
        {
            return _InsertNewAccountingHeadRoleDateService = InsertNewAccountingHeadRoleDateService ?? new InsertNewAccountingHeadRoleDateService(_context, _appLogService);
        }
    }

    private IUpdateAccountingHeadRoleDateService _UpdateAccountingHeadRoleDateService;
    public IUpdateAccountingHeadRoleDateService UpdateAccountingHeadRoleDateService
    {
        get
        {
            return _UpdateAccountingHeadRoleDateService = UpdateAccountingHeadRoleDateService ?? new UpdateAccountingHeadRoleDateService(_context);
        }
    }

    private IDeleteAccountingHeadRoleDateService _DeleteAccountingHeadRoleDateService;
    public IDeleteAccountingHeadRoleDateService DeleteAccountingHeadRoleDateService
    {
        get
        {
            return _DeleteAccountingHeadRoleDateService = DeleteAccountingHeadRoleDateService ?? new DeleteAccountingHeadRoleDateService(_context);
        }
    }
}