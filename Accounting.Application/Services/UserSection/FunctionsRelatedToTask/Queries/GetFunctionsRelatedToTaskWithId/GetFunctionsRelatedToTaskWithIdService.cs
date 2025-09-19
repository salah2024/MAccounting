using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskWithId;

public class GetFunctionsRelatedToTaskWithIdService : IGetFunctionsRelatedToTaskWithIdService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetFunctionsRelatedToTaskWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetFunctionsRelatedToTaskWithIdDto> GetFunctionsRelatedToTaskWithId(RequestGetFunctionsRelatedToTaskWithIdDto request)
    {
        try
        {
            var qurSelectFunctionsRelatedToTask = _context.FunctionsRelatedToTasks
                .Where(f => f.ID == request.FunctionsRelatedToTaskId).AsQueryable();
            if (qurSelectFunctionsRelatedToTask.Count() != 0)
            {
                var result = qurSelectFunctionsRelatedToTask.Select(x =>
                    new ResultGetFunctionsRelatedToTaskWithIdDto()
                    {
                        FunctionName = x.FunctionName,
                        ToolsOnFormId = x.ToolsOnFormId,
                        Description = x.Description
                    }).FirstOrDefault();
                return new ResultDto<ResultGetFunctionsRelatedToTaskWithIdDto>()
                {
                    IsSuccess = true,
                    Message = "The record found",
                    Data = result
                };
            }
            else
            {
                return new ResultDto<ResultGetFunctionsRelatedToTaskWithIdDto>()
                {
                    IsSuccess = false,
                    Message = "The record was not found",
                    Data = new ResultGetFunctionsRelatedToTaskWithIdDto()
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
            return new ResultDto<ResultGetFunctionsRelatedToTaskWithIdDto>()
            {
                IsSuccess = false,
                Message = "error in system",
                Data = new ResultGetFunctionsRelatedToTaskWithIdDto()
            };
        }
    }
}