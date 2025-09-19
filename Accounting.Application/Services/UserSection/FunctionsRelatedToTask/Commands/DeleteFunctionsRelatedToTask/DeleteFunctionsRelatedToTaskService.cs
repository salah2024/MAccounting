using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Commands.DeleteFunctionsRelatedToTask;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Commands.DeleteFunctionsRelatedToTask;

internal class DeleteFunctionsRelatedToTaskService : IDeleteFunctionsRelatedToTaskService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public DeleteFunctionsRelatedToTaskService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto DeleteFunctionRelatedToTask(RequestDeleteFunctionsRelatedToTaskDto request)
    {
        try
        {
            var qurSelectFunctionsRelatedToTask = _context.FunctionsRelatedToTasks.Where(f => f.ID == request.FunctionsRelatedToTaskId);
            if (qurSelectFunctionsRelatedToTask.Count() != 0)
            {
                var result = qurSelectFunctionsRelatedToTask.FirstOrDefault();
                result.IsDeleted = false;
                result.RemoveDateTime = DateTime.Now;
                _context.SaveChanges();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "Delete was successful"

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