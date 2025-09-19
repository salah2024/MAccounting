using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.Area.Queries.GetAllAreaWithCityId;
using Accounting.Application.Interface.RouteSection.Route.Queries.GetAllRouteWithAreaId;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Stimulsoft.Blockly.Model;

namespace Accounting.Application.Services.RouteSection.Route.Queries.GetAllRouteWithAreaId;

public class GetAllRouteWithAreaIdService(IDataBaseContext context,IHttpContextAccessor httpContextAccessor) : IGetAllRouteWithAreaIdService
{
    private IDataBaseContext _context = context;
    private IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    public async Task<Dictionary<Guid, string>> GetAllRouteWithAreaIdAsync(Guid areaId)
    {
        var userLanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        return await _context.Routes
            .OrderBy(o => o.Order)
            .Include(x => x.RouteTranslates)
            .Where(x => x.AreaId == areaId)
            .ToDictionaryAsync(x => x.ID,
                x => x.RouteTranslates
                    .Where(pt => pt.LanguageId == userLanguageId)
                    .Select(pt => pt.Name)
                    .FirstOrDefault() ?? x.Name
            );
    }
}



