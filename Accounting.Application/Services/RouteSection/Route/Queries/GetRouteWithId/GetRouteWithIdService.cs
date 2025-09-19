using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.Route.Queries.GetRouteWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.Route.Queries.GetRouteWithId;

public class GetRouteWithIdService: IGetRouteWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetRouteWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultRouteDto> GetRouteWithId(RequestRouteDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
            var qryRoute = _context.Routes.Where(x=>x.ID == Request.RouteId)
                .Select(p => new ResultRouteDto()
                {
                    Name = p.Name,
                    Lang = p.Lang,
                    Lat =  p.Lat,
                }).AsQueryable();
            if (qryRoute.Count() != 0)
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

                ResultRouteDto ResultRoute = qryRoute.FirstOrDefault();
                return new ResultDto<ResultRouteDto>()
                {
                    Data = ResultRoute,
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

                return new ResultDto<ResultRouteDto>()
                {
                    Data = new ResultRouteDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while getting record info";
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = strMessage
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<ResultRouteDto>()
            {
                Data = new ResultRouteDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}