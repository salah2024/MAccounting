using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllUnitsInDictionary;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllUnitsInDictionary;

public class GetAllUnitsInDictionaryService : IGetAllUnitsInDictionaryService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetAllUnitsInDictionaryService(
        IDataBaseContext context,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Dictionary<Guid, string>> ExecuteAsync()
    {
        var userLanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        var result = await _context.BaseInfos
            .OrderBy(x => x.Order)
            .Where(x => x.BaseInfoType.Name == "ProductUnit")
            .Select(x => new
            {
                Id = x.ID,
                Title = x.BaseInfoTranslates.Any(bit => bit.LanguageId == userLanguageId)
                ? x.BaseInfoTranslates.Single(bit => bit.LanguageId == userLanguageId).Name
                : x.Name
            })
            .ToListAsync();
        return result.ToDictionary(x => x.Id, x => x.Title);
    }
}