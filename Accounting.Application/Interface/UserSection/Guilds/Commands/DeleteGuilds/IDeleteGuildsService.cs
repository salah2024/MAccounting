using Accounting.Application.Services.UserSection.Guilds.Commands.DeleteGuilds;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Guilds.Commands.DeleteGuilds;

public interface IDeleteGuildsService
{
    public ResultDto DeleteGuilds(RequestDeleteGuildsDto Request);
}