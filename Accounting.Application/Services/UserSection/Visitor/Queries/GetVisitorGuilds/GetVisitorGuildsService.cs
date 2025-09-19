using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Queries.GetVisitorGuilds;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorGuilds;

public class GetVisitorGuildsService: IGetVisitorGuildsService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetVisitorGuildsService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultVisitorGuildsDto>> GetVisitorGuilds(RequestVisitorGuildsDto Request)
    {
        try
        {
            var ResultGuilds = _context.UserInfoGuildses.Include(x => x.Guilds).Where(x => x.UserInfoId == Request.VisitorId)
                .Select(p => new ResultVisitorGuildsDto()
                {
                    GuildId = p.Guilds.ID,
                    GuildName = p.Guilds.Name,
                    Description = p.Guilds.Description,
                }).ToList();
            return new ResultDto<List<ResultVisitorGuildsDto>>()
            {
                Data = ResultGuilds,
                IsSuccess = true,
                Message = "The list was returned correctly",
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while listing";
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = strMessage
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<List<ResultVisitorGuildsDto>>()
            {
                Data = new List<ResultVisitorGuildsDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}