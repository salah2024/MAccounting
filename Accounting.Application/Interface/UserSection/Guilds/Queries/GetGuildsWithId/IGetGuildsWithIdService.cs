using Accounting.Application.Services.UserSection.Guilds.Queries.GetGuildsWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Guilds.Queries.GetGuildsWithId;

public interface IGetGuildsWithIdService
{
    ResultDto<ResultGuildsDto> GetGuildsWithId(RequestGuildsDto Request);
}