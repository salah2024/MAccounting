using Accounting.Application.Services.UserSection.Guilds.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Guilds.Commands.UpdateGuilds;

public interface IUpdateGuildsService
{
    ResultDto UpdateGuilds(UpdateGuildsFrm Request);
}