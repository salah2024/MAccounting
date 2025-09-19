using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Commands.DeleteAccountGroup;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Commands.InsertNewAccountGroup;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Commands.UpdateAccountGroup;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAccountGroupForDetails;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAccountGroupWithIdService;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetAllNatureAccountGroup;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetGenerateCodeForAccountGroupInsert;
using Accounting.Application.Services.DocumentSection.AccountGroup.Commands.DeleteAccountGroup;
using Accounting.Application.Services.DocumentSection.AccountGroup.Commands.InsertNewAccountGroup;
using Accounting.Application.Services.DocumentSection.AccountGroup.Commands.UpdateAccountGroup;
using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupForDetails;
using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupWithId;
using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAllAccountGroup;
using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAllNatureForAccountGroup;
using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetGenerateCodeForAccountGroupInsert;
using DbLogger.Core.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.AccountingHead;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;

namespace Accounting.Application.Services.OtherSection.FacadPattern.AccountingHead;

public class AccountGroupFacad(IDataBaseContext context, IAppLogService appLogService,
    IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IAccountGroupFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IAppLogService _appLogService = appLogService;

    private IGetAllAccountGroupService _getAllAccountGroupService;
    public IGetAllAccountGroupService getAllAccountGroupService
    {
        get
        {
            return _getAllAccountGroupService = _getAllAccountGroupService ?? new GetAllAccountGroupService(_context, _appLogService);
        }
    }

    private IGetAccountGroupWithIdService _getAccountGroupWithIdService;
    public IGetAccountGroupWithIdService getAccountGroupWithIdService
    {
        get
        {
            return _getAccountGroupWithIdService = _getAccountGroupWithIdService ?? new GetAccountGroupWithIdService(_context, _appLogService);
        }
    }

    private IGetAccountGroupForDetailsService _getAccountGroupForDetailsService;
    public IGetAccountGroupForDetailsService getAccountGroupForDetailsService
    {
        get
        {
            return _getAccountGroupForDetailsService = _getAccountGroupForDetailsService ?? new GetAccountGroupForDetailsService(_context, _appLogService);
        }
    }

    private IInsertNewAccountGroupService _insertNewAccountGroupService;
    public IInsertNewAccountGroupService insertNewAccountGroupService
    {
        get
        {
            return _insertNewAccountGroupService = _insertNewAccountGroupService ?? new InsertNewAccountGroupService(_context, _appLogService);
        }
    }

    private IGetAllNatureAccountGroupService _GetAllNatureAccountGroupService;
    public IGetAllNatureAccountGroupService GetAllNatureAccountGroupService
    {
        get
        {
            return _GetAllNatureAccountGroupService = _GetAllNatureAccountGroupService ?? new GetAllNatureForAccountGroupService(_context, _appLogService);
        }
    }

    private IGetGenerateCodeForAccountGroupInsertService _getGenerateCodeForAccountGroupInsert;
    public IGetGenerateCodeForAccountGroupInsertService getGenerateCodeForAccountGroupInsert
    {
        get
        {
            return _getGenerateCodeForAccountGroupInsert = _getGenerateCodeForAccountGroupInsert ?? new GetGenerateCodeForAccountGroupInsertService(_context, _appLogService);
        }
    }

    private IDeleteAccountGroupService _deleteAccountGroupService;
    public IDeleteAccountGroupService deleteAccountGroupService
    {
        get
        {
            return _deleteAccountGroupService = _deleteAccountGroupService ?? new DeleteAccountGroupService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    //private  IGetAccountGroupForUpdateService _getAccountGroupForUpdateService;
    //public IGetAccountGroupForUpdateService getAccountGroupForUpdateService
    //{
    //    get
    //    {
    //        return _getAccountGroupForUpdateService = _getAccountGroupForUpdateService ?? new GetAccountGroupForUpdateService(_context,_appLogService);
    //    }
    //}

    private IUpdateAccountGroupService _updateAccountGroupService;
    public IUpdateAccountGroupService updateAccountGroupService
    {
        get
        {
            return _updateAccountGroupService = _updateAccountGroupService ?? new UpdateAccountGroupService(_context, _appLogService);
        }
    }

    //private IGetGenerateCodeForInsertService _getGenerateCodeForInsert;
    //public IGetGenerateCodeForInsertService getGenerateCodeForInsert
    //{
    //    get
    //    {
    //        return _getGenerateCodeForInsert ?? new GetGenerateCodeForInsertService(_context);
    //    }
    //}
}