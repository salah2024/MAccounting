using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllCityWithProvinceId;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllCityWithProvinceId;

public class GetAllCityWithProvinceIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllCityWithProvinceIdService
{
    private IDataBaseContext _context = context;
    private IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<Dictionary<Guid, string>> GetAllCityWithProvinceIdAsync(Guid provinceId)
    {
        var userLanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        return await _context.ProvinceCities
            .OrderBy(o => o.Priority)
            .Include(x => x.ProvinceCityTranslates)
            .Where(x => x.ParentId == provinceId)
            .ToDictionaryAsync(x => x.ID,
                x => x.ProvinceCityTranslates
                    .Where(pt => pt.LanguageId == userLanguageId)
                    .Select(pt => pt.Name)
                    .FirstOrDefault() ?? x.Name
            );
    }
}