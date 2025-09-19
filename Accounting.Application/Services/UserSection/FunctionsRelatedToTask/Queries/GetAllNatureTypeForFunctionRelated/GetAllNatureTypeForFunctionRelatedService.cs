using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.FunctionsRelatedToTask.Queries.GetAllNatureTypeForFunctionRelated;
using Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllNatureForFunctionRelated;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllNatureTypeForFunctionRelated;

public class GetAllNatureTypeForFunctionRelatedService:IGetAllNatureTypeForFunctionRelatedService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllNatureTypeForFunctionRelatedService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllNatureTypeForFunctionRelatedDto>> GetAllNatureTypeForFunctionRelated()
    {
        try
        {
            List<ResultGetAllNatureTypeForFunctionRelatedDto> result = _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(b => b.BaseInfoType.Name == "NatureTypeForFunctionsType").Select(x =>
                    new ResultGetAllNatureTypeForFunctionRelatedDto()
                    {
                        NatureId = x.ID,
                        NatureName = x.Name,
                        Order = x.Order,
                    }).OrderBy(x => x.Order).ToList();

            return new ResultDto<List<ResultGetAllNatureTypeForFunctionRelatedDto>>()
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
            return new ResultDto<List<ResultGetAllNatureTypeForFunctionRelatedDto>>()
            {
                IsSuccess = false,
                Message = "Error in System",
                Data = new List<ResultGetAllNatureTypeForFunctionRelatedDto>()
            };
        }

    }
}