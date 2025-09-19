using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Commands.InsertFunctionsRelatedToTask;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Commands.InsertFunctionsRelatedToTask;

public class AddNewFunctionRelatedToTaskService : IAddNewFunctionRelatedToTaskService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public AddNewFunctionRelatedToTaskService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private bool CheckTaskId(Guid taskId)
    {
        return _context.Tasks.Any(t => t.ParentId == taskId);
    }
    public ResultDto<ResultAddNewFunctionRelatedToTaskDto> AddNewFunctionRelatedToTask(AddFunctionRelatedToTaskFrm request)
    {
        try
        {
            if (CheckTaskId(request.TaskId))
            {
                clsFunctionsRelatedToTask functionsRelatedToTask = new clsFunctionsRelatedToTask()
                {
                    TaskId = request.TaskId,
                    ToolsOnFormId = request.ToolsOnFormId,
                    FunctionName = request.FunctionName,
                    Description = request.Description,
                    NatureType = request.NutureTypeId
                };
                _context.FunctionsRelatedToTasks.Add(functionsRelatedToTask);
                _context.SaveChanges();
                return new ResultDto<ResultAddNewFunctionRelatedToTaskDto>()
                {
                    IsSuccess = true,
                    Message = "insert was done correctly",
                    Data = new ResultAddNewFunctionRelatedToTaskDto()
                    {
                        FunctionRelatedToTaskId = functionsRelatedToTask.ID
                    }
                };
            }
            else
            {
                return new ResultDto<ResultAddNewFunctionRelatedToTaskDto>()
                {
                    IsSuccess = false,
                    Message = "task id is root",
                    Data = new ResultAddNewFunctionRelatedToTaskDto()
                };
            }
               
        }
        catch (Exception e)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);

            string strMessage = e.Message;
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = strMessage,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Information,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<ResultAddNewFunctionRelatedToTaskDto>()
            {
                IsSuccess = false,
                Message = "error in system",
                Data = new ResultAddNewFunctionRelatedToTaskDto()
            };
        }
    }
}