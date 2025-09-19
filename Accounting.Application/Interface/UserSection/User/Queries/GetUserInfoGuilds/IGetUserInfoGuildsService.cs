using Accounting.Application.Services.UserSection.User.Queries.GetUserInfoGuilds;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetUserInfoGuilds;

public interface IGetUserInfoGuildsService
{
    public ResultDto<List<ResultUserGuildsDto>> GetGuildsWithId(RequestUserGuildsDto Request);
}