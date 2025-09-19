using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedWithTaskId;
using Accounting.Application.Service.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedWithTaskId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedWithTaskId;

public class GetFunctionsRelatedWithTaskIdService: IGetFunctionsRelatedWithTaskIdService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public string strMessage;

    public GetFunctionsRelatedWithTaskIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetFunctionsRelatedWithTaskIdDto>> GetFunctionsRelatedWithTaskId(RequestGetFunctionsRelatedWithTaskIdDto request)
    {
        try
        {

            List<ResultGetFunctionsRelatedWithTaskIdDto> result = _context.FunctionsRelatedToTasks
                .Where(f => f.TaskId == request.TaskId).Select(s => new ResultGetFunctionsRelatedWithTaskIdDto()
                {
                    FunctionName = s.FunctionName,
                    FunctionsRelatedId = s.ID
                }).ToList();
            return new ResultDto<List<ResultGetFunctionsRelatedWithTaskIdDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = result,
                ListCount = result.Count()
            };
        }
        catch (Exception e)
        {
            Guid UserId = new Guid();
            strMessage = e.Message;
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = strMessage,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Information,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<List<ResultGetFunctionsRelatedWithTaskIdDto>>()
            {
                IsSuccess = false,
                Message = "Error In System",
                Data = new List<ResultGetFunctionsRelatedWithTaskIdDto>(),
                ListCount = 0
            };
        }
    }
}