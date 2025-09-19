using Accounting.Application.Services.UserSection.Guilds.Commands.InsertNewGuilds;
using Accounting.Application.Services.UserSection.Guilds.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Guilds.Commands.InsertNewGuilds;

public interface IInsertNewGuildsService
{
    ResultDto<ResultAddNewGuildsDto> InsertNewGuilds(NewGuildsFrm request);

}