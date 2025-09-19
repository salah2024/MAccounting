using Accounting.Application.Interface.RouteSection.Area.Queries.GetAllAreaWithCityId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.RouteSection.Area.Queries.GetAllAreaWithCityId
{
    public class GetAllAreaWithCityIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllAreaWithCityIdService
    {
        private IDataBaseContext _context = context;
        private IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public async Task<Dictionary<Guid, string>> GetAllAreaWithCityIdAsync(Guid cityId)
        {
            var userLanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
            return await _context.Areas
                .OrderBy(o => o.Order)
                .Include(x => x.AreaTranslates)
                .Where(x => x.ProvinceCityId == cityId)
                .ToDictionaryAsync(x => x.ID,
                    x => x.AreaTranslates
                        .Where(pt => pt.LanguageId == userLanguageId)
                        .Select(pt => pt.Name)
                        .FirstOrDefault() ?? x.Name
                );
        }
    }
}
