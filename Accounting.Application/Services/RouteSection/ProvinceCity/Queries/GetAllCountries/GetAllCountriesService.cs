using Accounting.Application.Interface.RouteSection.ProvinceCity.Queries.GetAllCountries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Stimulsoft.Blockly.Model;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Queries.GetAllCountries
{
    public class GetAllCountriesService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
        : IGetAllCountriesService
    {
        private readonly IDataBaseContext _context = context;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public async Task<Dictionary<Guid, string>> GetAllCountryAsync()
        {
            var userLanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
            return await _context.ProvinceCities
                .OrderBy(o=>o.Priority)
                .Include(x => x.ProvinceCityTranslates)
                .Where(x => x.ParentId == null)
                .ToDictionaryAsync(x => x.ID,
                    x => x.ProvinceCityTranslates
                        .Where(pt => pt.LanguageId == userLanguageId)
                        .Select(pt => pt.Name)
                        .FirstOrDefault() ?? x.Name
                );
            
        }
    }
}
