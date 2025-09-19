using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetUserInfoGuilds;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetUserInfoGuilds;

public class GetUserInfoGuildsService: IGetUserInfoGuildsService
{
    private readonly IDataBaseContext _context;
    public GetUserInfoGuildsService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultUserGuildsDto>> GetGuildsWithId(RequestUserGuildsDto Request)
    {
        var ResultGuilds = _context.UserInfoGuildses.Include(x => x.Guilds).Where(x => x.UserInfoId == Request.UserId)
            .Select(p => new ResultUserGuildsDto()
            {
                GuildId = p.Guilds.ID,
                GuildName = p.Guilds.Name,
                Description = p.Guilds.Description,
            }).ToList();
        return new ResultDto<List<ResultUserGuildsDto>>()
        {
            Data = ResultGuilds,
            IsSuccess = true,
            Message = "The list was returned correctly",
        };
    }
}