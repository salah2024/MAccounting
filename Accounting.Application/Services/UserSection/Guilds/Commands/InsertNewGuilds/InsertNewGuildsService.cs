using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Guilds.Commands.InsertNewGuilds;
using Accounting.Application.Services.UserSection.Guilds.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Guilds;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Guilds.Commands.InsertNewGuilds;

public class InsertNewGuildsService: IInsertNewGuildsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public InsertNewGuildsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultAddNewGuildsDto> InsertNewGuilds(NewGuildsFrm request)
    {
        LoggedSave loggedSave = new LoggedSave(_appLogService);
        try
        {
            clsGuild Guilds = new clsGuild()
            {
                Name = request.Name,
                Description = request.Description,
            };
            _context.Guilds.Add(Guilds);
            _context.SaveChanges();

            string strMessage = "insert was done correctly";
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

            return new ResultDto<ResultAddNewGuildsDto>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new ResultAddNewGuildsDto()
                {
                    GuildsId = Guilds.ID,
                }
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while inserting";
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

            return new ResultDto<ResultAddNewGuildsDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultAddNewGuildsDto(),
            };
        }
    }
}