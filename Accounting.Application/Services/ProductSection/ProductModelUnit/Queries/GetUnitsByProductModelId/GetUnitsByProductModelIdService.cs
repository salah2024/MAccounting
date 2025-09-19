using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelUnit.Queries.GetUnitsByProductModelId;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.ProductModelUnit.Queries.GetUnitsByProductModelId;

public class GetUnitsByProductModelIdService : IGetUnitsByProductModelIdService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetUnitsByProductModelIdService(
        IDataBaseContext context,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Dictionary<Guid, string>> ExecuteAsync(Guid productModelId)
    {
        var userLanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        var productModelDefaultLevel = await GetProductModelLevelDefaultLevel(productModelId);

        var result = await _context.ProductModelUnits.Where(x => x.IsActive)
            .Where(x => x.ProductModelId == productModelId)
            .Where(x => x.Level >= productModelDefaultLevel)
            .OrderBy(x => x.Level)
            .Select(x => new
            {
                Id = x.ID,
                Title = x.BaseInfo.BaseInfoTranslates.Any(bit => bit.LanguageId == userLanguageId)
                    ? x.BaseInfo.BaseInfoTranslates.Single(bit => bit.LanguageId == userLanguageId).Name
                    : x.BaseInfo.Name
            })
            .ToListAsync();

        // چرا کل عملیات با
        // ToDictionary
        // انجام نشده است ؟ چون با
        // ToDictionary
        // نمیتوان روی
        // BaseInfoTranslates
        // کوئری زد
        return result.ToDictionary(x => x.Id, x => x.Title);
    }

    private async Task<int> GetProductModelLevelDefaultLevel(Guid productModelId)
    {
        var result = await _context.ProductModelUnits
            .Where(x =>
                x.ProductModelId == productModelId
                && x.IsDefault)
            .Select(x => x.Level).SingleAsync();
        return result;
    }
}