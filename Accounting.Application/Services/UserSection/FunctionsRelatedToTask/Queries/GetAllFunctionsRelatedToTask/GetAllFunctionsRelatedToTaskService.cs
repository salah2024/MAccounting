using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllFunctionsRelatedToTask;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllFunctionsRelatedToTask;

public class GetAllFunctionsRelatedToTaskService : IGetAllFunctionsRelatedToTaskService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllFunctionsRelatedToTaskService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllFunctionsRelatedToTaskDto>> GetAllFunctionsRelatedToTask(RequestGetAllFunctionsRelatedToTaskDto request)
    {
        try
        {
            int rowsCount = 0;
            var result = _context.FunctionsRelatedToTasks.Select(x =>
                new ResultGetAllFunctionsRelatedToTaskDto()
                {
                    FunctionName = x.FunctionName,
                    ToolsOnFormId = x.ToolsOnFormId,
                    Description = x.Description
                }).ToPaged(request.Page,request.PageSize,out rowsCount).ToList();
            return new ResultDto<List<ResultGetAllFunctionsRelatedToTaskDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = result,
                ListCount = rowsCount
            };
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
            return new ResultDto<List<ResultGetAllFunctionsRelatedToTaskDto>>()
            {
                IsSuccess = false,
                Message = "error in system",
                Data = new List<ResultGetAllFunctionsRelatedToTaskDto>(),
                ListCount = 0
                    
            };
        }
    }
}