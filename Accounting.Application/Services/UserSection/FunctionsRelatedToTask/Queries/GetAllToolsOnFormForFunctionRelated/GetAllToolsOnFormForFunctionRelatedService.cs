using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllToolsOnFormForFunctionRelated;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllToolsOnFormForFunctionRelated;



public class GetAllToolsOnFormForFunctionRelatedService: IGetAllToolsOnFormForFunctionRelatedService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllToolsOnFormForFunctionRelatedService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllToolsOnFormForFunctionRelatedDto>> GetAllToolsOnFormForFunctionRelated()
    {
        try
        {
            List<ResultGetAllToolsOnFormForFunctionRelatedDto> result = _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(b => b.BaseInfoType.Name == "ToolsOnForm").Select(x =>
                    new ResultGetAllToolsOnFormForFunctionRelatedDto()
                    {
                        ToolsOnFormId = x.ID,
                        ToolsOnFormName = x.Name,
                        Order = x.Order
                    }).OrderBy(x=>x.Order).ToList();
            return new ResultDto<List<ResultGetAllToolsOnFormForFunctionRelatedDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = result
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
            return new ResultDto<List<ResultGetAllToolsOnFormForFunctionRelatedDto>>()
            {
                IsSuccess = false,
                Message = "error in system",
                Data = new List<ResultGetAllToolsOnFormForFunctionRelatedDto>()
            };
        }
    }
}