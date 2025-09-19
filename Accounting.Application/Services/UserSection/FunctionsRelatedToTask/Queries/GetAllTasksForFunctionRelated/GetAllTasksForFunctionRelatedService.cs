using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllTasksForFunctionRelated;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllTasksForFunctionRelated;

public class GetAllTasksForFunctionRelatedService: IGetAllTasksForFunctionRelatedService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllTasksForFunctionRelatedService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllTasksForFunctionRelatedDto>> GetAllTasksForFunctionRelated()
    {
        try
        {
            List<ResultGetAllTasksForFunctionRelatedDto> lstTask = _context.Tasks.Select(x =>
                new ResultGetAllTasksForFunctionRelatedDto()
                {
                    Id = x.ID,
                    ParentId = x.ParentId,
                    Name = x.Name,
                    Description = x.Description

                }).ToList();
            return new ResultDto<List<ResultGetAllTasksForFunctionRelatedDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = lstTask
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
            return new ResultDto<List<ResultGetAllTasksForFunctionRelatedDto>>()
            {
                IsSuccess = false,
                Message = "error in system",
                Data = new List<ResultGetAllTasksForFunctionRelatedDto>()
            };
        }
    }
}