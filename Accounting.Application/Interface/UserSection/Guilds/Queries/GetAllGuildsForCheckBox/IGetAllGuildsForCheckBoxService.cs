using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildsForCheckBox;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuildsForCheckBox;

public interface IGetAllGuildsForCheckBoxService
{
    ResultDto<List<ResultAllGuildsForCheckBoxDto>> GetAllGuilds();
}