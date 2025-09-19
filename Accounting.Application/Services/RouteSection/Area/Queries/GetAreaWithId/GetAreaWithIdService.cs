using Accounting.Application.Interface.RouteSection.Area.Queries.GetAreaWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.RouteSection.Area.Queries.GetAreaWithId;

public class GetAreaWithIdService: IGetAreaWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAreaWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultAreaDto> GetAreaWithId(RequestAreaDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            var qryArea = _context.Areas.Where(x=>x.ID == Request.AreaId)
                .Select(p => new ResultAreaDto()
                {
                    Name = p.Name,
                    Lang = p.Lang,
                    Lat  = p.Lat
                }).AsQueryable();
            if (qryArea.Count() != 0)
            {
                string strMessage = "The record found";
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

                ResultAreaDto ResultArea = qryArea.FirstOrDefault();
                return new ResultDto<ResultAreaDto>()
                {
                    Data = ResultArea,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";
                Guid UserId = new Guid();
                LoggPropertyDto loggProperty = new LoggPropertyDto
                {
                    Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                    Message = strMessage,
                    Logger = UserId.ToString(),
                    logLevel = LogLevel.Warning,
                    ApplicationName = "Warning"
                };
                loggedSave.LoggedSaveMethod(loggProperty);

                return new ResultDto<ResultAreaDto>()
                {
                    Data = new ResultAreaDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while getting record info";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<ResultAreaDto>()
            {
                Data = new ResultAreaDto(),
                IsSuccess = false,
                Message = strMessage
            };
        }
    }

}