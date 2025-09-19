using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Guilds.Queries.ViewGuildsDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Guilds.Queries.ViewGuildsDetails;

public class ViewGuildsDetailsService: IViewGuildsDetailsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public ViewGuildsDetailsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGuildsForDetailsDto> ViewGuildsDetails(RequestGuildsForDetailsDto Request)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            var qryGuilds = _context.Guilds.Where(x=>x.ID == Request.GuildId)
                .Select(p => new ResultGuildsForDetailsDto()
                {
                    Name = p.Name,
                    Description = p.Description,
                }).AsQueryable();
            if (qryGuilds.Count() != 0)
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

                ResultGuildsForDetailsDto ResultGuilds = qryGuilds.FirstOrDefault();
                return new ResultDto<ResultGuildsForDetailsDto>()
                {
                    Data = ResultGuilds,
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

                return new ResultDto<ResultGuildsForDetailsDto>()
                {
                    Data = new ResultGuildsForDetailsDto(),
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

            return new ResultDto<ResultGuildsForDetailsDto>()
            {
                Data = new ResultGuildsForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }

}