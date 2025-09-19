using Accounting.Application.Services.ProductSection.ProductGuild.Queries.GetAllGuildsForInsertProductGuild;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.ProductSection.ProductGuild.Queries.GetAllGuildsForInsertProductGuild;

public interface IGetAllGuildsForInsertProductGuildService
{
    ResultDto<List<ResultAllGuildsForInsertProductGuildDto>> GetAllGuildsForInsertProductGuild();
}