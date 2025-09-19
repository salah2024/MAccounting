using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuilds;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuilds;

public interface IGetAllGuildsService
{
    Task<ResultDto<List<ResultGetAllGuildsDto>>> GetAllGuilds(RequestGetAllGuildsDto Request);
}