using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuildsWithLanguageId;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildsWithLanguageId;

public class GetAllGuildsWithLanguageIdService(IDataBaseContext context) : IGetAllGuildsWithLanguageIdService
{
    public Task<Dictionary<Guid, string>> ExecuteAsync(Guid languageId)
    {
        return context.Guilds
            .Include(x => x.GuildsTranslates)
            .ToDictionaryAsync(x => x.ID, x => x.GuildsTranslates.Where(gt => gt.LanguageId == languageId)
                .Select(gt => gt.Name)
                .FirstOrDefault() ?? x.Name);
    }
}
