using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllProvinceWithCountryId;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllProvinceWithCountryId;

public class GetAllProvinceWithCountryIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllProvinceWithCountryIdService
{
    private IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<Dictionary<Guid, string>> GetAllProvinceWithCountryIdAsync(Guid countryId)
    {
        var userLanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        return await _context.ProvinceCities
            .OrderBy(o => o.Priority)
            .Include(x => x.ProvinceCityTranslates)
            .Where(x => x.ParentId == countryId)
            .ToDictionaryAsync(x => x.ID,
                x => x.ProvinceCityTranslates
                    .Where(pt => pt.LanguageId == userLanguageId)
                    .Select(pt => pt.Name)
                    .FirstOrDefault() ?? x.Name
            );
    }
}