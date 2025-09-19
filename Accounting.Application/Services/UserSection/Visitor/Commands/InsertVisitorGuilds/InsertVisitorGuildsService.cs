using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitorGuilds;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Guilds;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorGuilds;

public class InsertVisitorGuildsService: IInsertVisitorGuildsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public InsertVisitorGuildsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto InsertVisitorGuild(RequestVisitorGuildListForInsertDto Request)
    {
        try
        {
            Guid VisitorId = Request.VisitorId;
            var AllVisitorGuilds = _context.UserInfoGuildses.Where(x => x.UserInfoId == VisitorId).ToList();

            foreach (var item in AllVisitorGuilds)
            {
                item.IsDeleted = true;
                item.RemoveDateTime = DateTime.Now;
            }

            foreach (var item in Request.lstGuildId)
            {
                clsUserInfoGuilds userInGuild = new clsUserInfoGuilds()
                {
                    UserInfoId = VisitorId,
                    GuildsId = item,
                };
                _context.UserInfoGuildses.Add(userInGuild);
            }
            _context.SaveChanges();

            string strMessage = "insert was done correctly";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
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

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}