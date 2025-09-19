using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetCountriesProvincesCitiesInTree;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetCountriesProvincesCitiesInTree;

public class GetCountriesProvincesCitiesInTreeService : IGetCountriesProvincesCitiesInTreeService
{
    private readonly IDataBaseContext _context;

    public GetCountriesProvincesCitiesInTreeService(IDataBaseContext context)
    {
        _context = context;
    }

    public async Task<object> ExecuteAsync(Guid userLanguageId)
    {
        var result = await _context.ProvinceCities
            .Where(country => country.ParentId == null)
            .OrderBy(country => country.Priority)
            .Select(country => new
            {
                Title = country.ProvinceCityTranslates.Any(pc => pc.LanguageId == userLanguageId)
                ? country.ProvinceCityTranslates.Single(pc => pc.LanguageId == userLanguageId).Name : country.Name,
                Id = country.ID,
                Provinces = country.Children.OrderBy(p => p.Priority).Select(p => new 
                {
                    Title = p.ProvinceCityTranslates.Any(pc => pc.LanguageId == userLanguageId)
                    ? p.ProvinceCityTranslates.Single(pc => pc.LanguageId == userLanguageId).Name : p.Name,
                    Id = p.ID,
                    Cities = p.Children.OrderBy(c => c.Priority).Select(c => new
                    {
                        Title = c.ProvinceCityTranslates.Any(pc => pc.LanguageId == userLanguageId)
                        ? c.ProvinceCityTranslates.Single(pc => pc.LanguageId == userLanguageId).Name : c.Name,
                        Id = c.ID,
                        Areas = c.Areas.OrderBy(a => a.Order).Select(a => new
                        {
                            Title = a.AreaTranslates.Any(at => at.LanguageId == userLanguageId)
                            ? a.AreaTranslates.Single(at => at.LanguageId == userLanguageId).Name : a.Name,
                            Id = a.ID,
                            Routes = a.Routes.OrderBy(r => r.Order).Select(r => new
                            {
                                Title = r.RouteTranslates.Any(rt => rt.LanguageId == userLanguageId)
                                ? r.RouteTranslates.Single(rt => rt.LanguageId == userLanguageId).Name : r.Name,
                                Id = r.ID
                            })
                        })
                    })
                })
            })
            .ToListAsync();
        return result;
    }
}