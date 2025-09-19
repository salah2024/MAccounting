using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.WorkFollow.WorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.ActiveDeActiveWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.DeleteWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.InsertWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Commands.UpdateWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllRoleForWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllUsersWithRoleIdForWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollow;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollowTypeForWorkFollowInsert;
using Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetWorkFollowWithId;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Commands.ActiveDeActiveWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Commands.DeleteWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Commands.InsertWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Commands.UpdateWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllRoleForWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllUsersWithRoleIdForWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollow;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollowTypeForWorkFollowInsert;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetWorkFollowReceiverType;
using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetWorkFollowWithId;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.WorkFollow.WorkFollow;

public class WorkFollowFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IWorkFollowFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IAppLogService _appLogService = appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;


    private IGetAllWorkFollowTypeForWorkFollowInsertService _getAllWorkFollowTypeForWorkFollowInsertService;
    public IGetAllWorkFollowTypeForWorkFollowInsertService getAllWorkFollowTypeForWorkFollowInsertService
    {
        get
        {
            return _getAllWorkFollowTypeForWorkFollowInsertService = _getAllWorkFollowTypeForWorkFollowInsertService ?? new GetAllWorkFollowTypeForWorkFollowInsertService(_context, _appLogService);
        }
    }
    private IGetAllWorkFollowService _getAllWorkFollowService;
    public IGetAllWorkFollowService getAllWorkFollowService
    {
        get
        {
            return _getAllWorkFollowService = _getAllWorkFollowService ?? new GetAllWorkFollowService(_context, _appLogService);
        }
    }

    private IGetWorkFollowWithIdService _getWorkFollowWithIdService;
    public IGetWorkFollowWithIdService getWorkFollowWithIdService
    {
        get
        {
            return _getWorkFollowWithIdService = _getWorkFollowWithIdService ?? new GetWorkFollowWithIdService(_context, _appLogService);
        }
    }

    private IInsertWorkFollowService _inserWorkFollowService;
    public IInsertWorkFollowService inserWorkFollowService
    {
        get
        {
            return _inserWorkFollowService = _inserWorkFollowService ?? new InsertWorkFollowService(_context, _dateTimeService, _httpContextAccessor);
        }
    }
    private IActiveDeActiveWorkFollowService _activeDeActiveWorkFollowService;
    public IActiveDeActiveWorkFollowService activeDeActiveWorkFollowService
    {
        get
        {
            return _activeDeActiveWorkFollowService = _activeDeActiveWorkFollowService ?? new ActiveDeActiveWorkFollowService(_context, _appLogService);
        }
    }

    private IUpdateWorkFollowService _updateWorkFollowService;
    public IUpdateWorkFollowService updateWorkFollowService
    {
        get
        {
            return _updateWorkFollowService = _updateWorkFollowService ?? new UpdateWorkFollowService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IDeleteWorkFollowService _deleteWorkFollowService;
    public IDeleteWorkFollowService deleteWorkFollowService
    {
        get
        {
            return _deleteWorkFollowService = _deleteWorkFollowService ?? new DeleteWorkFollowService(_context, _dateTimeService, _httpContextAccessor);
        }
    }
    private IGetAllRoleForWorkFollowService _getAllRoleForWorkFollowService;
    public IGetAllRoleForWorkFollowService getAllRoleForWorkFollowService
    {
        get
        {
            return _getAllRoleForWorkFollowService = _getAllRoleForWorkFollowService ?? new GetAllRoleForWorkFollowService(_context, _appLogService);
        }
    }
    private IGetAllUsersWithRoleIdForWorkFollowService _getAllUsersWithRoleIdForWorkFollowService;
    public IGetAllUsersWithRoleIdForWorkFollowService getAllUsersWithRoleIdForWorkFollowService
    {
        get
        {
            return _getAllUsersWithRoleIdForWorkFollowService = _getAllUsersWithRoleIdForWorkFollowService ?? new GetAllUsersWithRoleIdForWorkFollowService(_context, _appLogService);
        }
    }
    private IGetWorkFollowReceiverTypeService _getWorkFollowReceiverTypeService;
    public IGetWorkFollowReceiverTypeService getWorkFollowReceiverTypeService
    {
        get
        {
            return _getWorkFollowReceiverTypeService = _getWorkFollowReceiverTypeService ?? new GetWorkFollowReceiverTypeService(_context, _appLogService);
        }
    }
}