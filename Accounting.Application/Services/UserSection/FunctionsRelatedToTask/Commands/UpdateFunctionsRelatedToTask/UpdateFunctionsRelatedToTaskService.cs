using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Commands.UpdateFunctionsRelatedToTask;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Commands.UpdateFunctionsRelatedToTask;

public class UpdateFunctionsRelatedToTaskService : IUpdateFunctionsRelatedToTaskService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public UpdateFunctionsRelatedToTaskService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateFunctionsRelatedToTask(UpdateFunctionsRelatedToTaskFrm request)
    {
        try
        {
            var qurSelectFunctionsRelatedToTask = _context.FunctionsRelatedToTasks.Where(f => f.ID == request.FunctionsRelatedToTaskId);
            if (qurSelectFunctionsRelatedToTask.Count() != 0)
            {
                var result = qurSelectFunctionsRelatedToTask.FirstOrDefault();
                result.TaskId = request.TaskId;
                result.ToolsOnFormId = request.ToolsOnFormId;
                result.FunctionName = request.FunctionName;
                result.Description = request.Description;
                result.NatureType = request.NatureTypeId;
                result.UpdateDateTime = DateTime.Now;
                _context.SaveChanges();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "Update was successful"
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "The record was not found"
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
                ApplicationName = "Information"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }

    }
}