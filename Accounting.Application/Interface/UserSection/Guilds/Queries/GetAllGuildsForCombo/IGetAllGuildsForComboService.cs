using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildsForCombo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuildsForCombo;

public interface IGetAllGuildsForComboService
{
    Task<ResultDto<ResultGetAllGuildsForComboDto>> ExecuteAsync(RequestGetAllGuildsForComboDto request);
}