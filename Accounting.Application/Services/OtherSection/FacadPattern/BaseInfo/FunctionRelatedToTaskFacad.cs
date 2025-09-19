using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Commands.DeleteFunctionsRelatedToTask;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Commands.InsertFunctionsRelatedToTask;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Commands.UpdateFunctionsRelatedToTask;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllFunctionsRelatedToTask;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllNatureTypeForFunctionRelated;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllTasksForFunctionRelated;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllToolsOnFormForFunctionRelated;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskForDetails;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskWithId;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedWithTaskId;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Commands.DeleteFunctionsRelatedToTask;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Commands.InsertFunctionsRelatedToTask;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Commands.UpdateFunctionsRelatedToTask;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllFunctionsRelatedToTask;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllNatureTypeForFunctionRelated;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllTasksForFunctionRelated;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllToolsOnFormForFunctionRelated;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskForDetails;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskWithId;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedWithTaskId;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.BaseInfo;

public class FunctionRelatedToTaskFacad : IFunctionRelatedToTaskFacad
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public FunctionRelatedToTaskFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    private IGetAllFunctionsRelatedToTaskService _GetAllFunctionsRelatedToTaskService;
    public IGetAllFunctionsRelatedToTaskService GetAllFunctionsRelatedToTaskService
    {
        get
        {
            return _GetAllFunctionsRelatedToTaskService = _GetAllFunctionsRelatedToTaskService ?? new GetAllFunctionsRelatedToTaskService(_context, _appLogService);
        }
    }

    private IAddNewFunctionRelatedToTaskService _AddNewFunctionRelatedToTaskService;
    public IAddNewFunctionRelatedToTaskService AddNewFunctionRelatedToTaskService
    {
        get
        {
            return _AddNewFunctionRelatedToTaskService = _AddNewFunctionRelatedToTaskService ?? new AddNewFunctionRelatedToTaskService(_context, _appLogService);
        }
    }

    private IUpdateFunctionsRelatedToTaskService _UpdateFunctionsRelatedToTaskService;
    public IUpdateFunctionsRelatedToTaskService UpdateFunctionsRelatedToTaskService
    {
        get
        {
            return _UpdateFunctionsRelatedToTaskService ?? new UpdateFunctionsRelatedToTaskService(_context, _appLogService);
        }
    }

    private IDeleteFunctionsRelatedToTaskService _DeleteFunctionsRelatedToTaskService;
    public IDeleteFunctionsRelatedToTaskService DeleteFunctionsRelatedToTaskService
    {
        get
        {
            return _DeleteFunctionsRelatedToTaskService = _DeleteFunctionsRelatedToTaskService ?? new DeleteFunctionsRelatedToTaskService(_context, _appLogService);
        }
    }

    private IGetFunctionsRelatedToTaskForDetailsService _GetFunctionsRelatedToTaskForDetailsService;
    public IGetFunctionsRelatedToTaskForDetailsService GetFunctionsRelatedToTaskForDetailsService
    {
        get
        {
            return _GetFunctionsRelatedToTaskForDetailsService = _GetFunctionsRelatedToTaskForDetailsService ??
                                                                 new GetFunctionsRelatedToTaskForDetailsService(_context, _appLogService);
        }
    }

    private IGetFunctionsRelatedToTaskWithIdService _GetFunctionsRelatedToTaskWithIdService;
    public IGetFunctionsRelatedToTaskWithIdService GetFunctionsRelatedToTaskWithIdService
    {
        get
        {
            return _GetFunctionsRelatedToTaskWithIdService = _GetFunctionsRelatedToTaskWithIdService ?? new GetFunctionsRelatedToTaskWithIdService(_context, _appLogService);
        }
    }

    private IGetAllNatureTypeForFunctionRelatedService _GetAllNatureTypeForFunctionRelatedService;
    public IGetAllNatureTypeForFunctionRelatedService GetAllNatureTypeForFunctionRelatedService
    {
        get
        {
            return _GetAllNatureTypeForFunctionRelatedService = _GetAllNatureTypeForFunctionRelatedService ?? new GetAllNatureTypeForFunctionRelatedService(_context, _appLogService);
        }
    }

    private IGetAllTasksForFunctionRelatedService _GetAllTasksForFunctionRelatedService;
    public IGetAllTasksForFunctionRelatedService GetAllTasksForFunctionRelatedService
    {
        get
        {
            return _GetAllTasksForFunctionRelatedService = _GetAllTasksForFunctionRelatedService ?? new GetAllTasksForFunctionRelatedService(_context, _appLogService);
        }

    }

    private IGetAllToolsOnFormForFunctionRelatedService _GetAllToolsOnFormForFunctionRelatedService;
    public IGetAllToolsOnFormForFunctionRelatedService GetAllToolsOnFormForFunctionRelatedService
    {
        get
        {
            return _GetAllToolsOnFormForFunctionRelatedService = _GetAllToolsOnFormForFunctionRelatedService ?? new GetAllToolsOnFormForFunctionRelatedService(_context, _appLogService);
        }
    }

    private IGetFunctionsRelatedWithTaskIdService _GetFunctionsRelatedWithTaskIdService;
    public IGetFunctionsRelatedWithTaskIdService GetFunctionsRelatedWithTaskIdService
    {
        get
        {
            return _GetFunctionsRelatedWithTaskIdService = _GetFunctionsRelatedWithTaskIdService ?? new GetFunctionsRelatedWithTaskIdService(_context, _appLogService);
        }
    }
}