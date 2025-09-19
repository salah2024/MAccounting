namespace Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuildsWithLanguageId;

public interface IGetAllGuildsWithLanguageIdService
{
    Task<Dictionary<Guid, string>> ExecuteAsync(Guid languageId);
}
