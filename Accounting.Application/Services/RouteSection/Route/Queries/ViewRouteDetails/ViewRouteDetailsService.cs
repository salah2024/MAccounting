using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.Route.Queries.ViewRouteDetails;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.Route.Queries.ViewRouteDetails;

public class ViewRouteDetailsService: IViewRouteDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public ViewRouteDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultRouteForDetailsDto> ViewRouteDetails(RequestRouteForDetailsDto Request, ResultGetTokenDto resultGetTokenDto)
    {
            
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
            var qryRoute = _context.Routes.Where(x=>x.ID == Request.RouteId)
                .Select(p => new ResultRouteForDetailsDto()
                {
                    Name = p.RouteTranslates.FirstOrDefault(r => r.LanguageId == languageId) != null ?
                        p.RouteTranslates.FirstOrDefault(r => r.LanguageId == languageId).Name : p.Name,
                    Lang = p.Lang,
                    Lat = p.Lat,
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

                ResultRouteForDetailsDto ResultRoute = qryRoute.FirstOrDefault();
                return new ResultDto<ResultRouteForDetailsDto>()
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

                return new ResultDto<ResultRouteForDetailsDto>()
                {
                    Data = new ResultRouteForDetailsDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while getting Details";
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

            return new ResultDto<ResultRouteForDetailsDto>()
            {
                Data = new ResultRouteForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }

}