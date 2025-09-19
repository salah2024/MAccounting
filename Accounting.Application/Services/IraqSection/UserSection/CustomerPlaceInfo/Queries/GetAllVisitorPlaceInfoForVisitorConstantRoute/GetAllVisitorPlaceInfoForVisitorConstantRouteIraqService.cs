using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Queries.GetAllVisitorPlaceInfoForVisitorPlan;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllVisitorPlaceInfoForVisitorConstantRoute;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllVisitorPlaceInfoForVisitorConstantRouteIraq;

public class GetAllVisitorPlaceInfoForVisitorConstantRouteIraqService : IGetAllVisitorPlaceInfoForVisitorPlanIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetAllVisitorPlaceInfoForVisitorConstantRouteIraqService(
        IDataBaseContext context,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ResultDto<List<CustomerForVisitorConstantRouteIraqDto>>> ExecuteAsync(RequestGetAllVisitorPlaceInfoForVisitorConstantRouteIraqDto request)
    {
        var result = new ResultDto<List<CustomerForVisitorConstantRouteIraqDto>>()
        {
            IsSuccess = true
        };

        var query = _context.CustomerPlaceInfo.AsQueryable();

        foreach (var visitorPlanRoute in request.VisitorPlanRoutes)
        {
            var routeId = visitorPlanRoute.RouteId;
            List<Guid?> guildIds = visitorPlanRoute
                .CustomGuildAndCategories
                .Where(x => x.CategoryId == null)
                .Select(x => x.GuildId)
                .ToList();
            var categoryIds = visitorPlanRoute
                .CustomGuildAndCategories
                .Where(x => x.CategoryId == null)
                .Select(x => x.GuildId)
                .ToList();
            var categoryAndGuildIds = visitorPlanRoute
                .CustomGuildAndCategories
                .Where(x => x is { GuildId: not null, CategoryId: not null })
                .ToList();
            var guildIdsFromCategoryAndGuildIds = categoryAndGuildIds.Select(x => x.GuildId).ToList();
            var categoryIdsFromCategoryAndGuildIds = categoryAndGuildIds.Select(x => x.CategoryId).ToList();
            query = query.Concat(query.Where(x => x.RouteId == routeId ||
                                                  x.Route.AreaId == routeId ||
                                                  x.Route.Area.ProvinceCityId == routeId ||
                                                  x.Route.Area.ProvinceCity.Parent.ID == routeId ||
                                                  x.Route.Area.ProvinceCity.Parent.Parent.ID == routeId 
                                                  //&& guildIds.Contains(x.GuildId)
                                                  ));
            //برای هر مغازه چندین صنف انتخاب شده است
            foreach (var guild in guildIds)
            {
                if (guild!=null)
                    query = query.Concat(query.Where(x => x.CustomerPlaceInfoGuilds.Select(x=>x.GuildId).ToList().Contains(guild.Value)));
            }
            query = query.Concat(query.Where(x => x.RouteId == routeId ||
                                                  x.Route.AreaId == routeId ||
                                                  x.Route.Area.ProvinceCityId == routeId ||
                                                  x.Route.Area.ProvinceCity.Parent.ID == routeId ||
                                                  x.Route.Area.ProvinceCity.Parent.Parent.ID == routeId 
                                                  //&& x.Guild.CategoryGuilds.Any(cg => categoryIds.Contains(cg.CategoryId))
                                                  ));
            query = query.Concat(query.Where(x => x.RouteId == routeId ||
                                                  x.Route.AreaId == routeId ||
                                                  x.Route.Area.ProvinceCityId == routeId ||
                                                  x.Route.Area.ProvinceCity.Parent.ID == routeId ||
                                                  x.Route.Area.ProvinceCity.Parent.Parent.ID == routeId 
                                                  //&& guildIdsFromCategoryAndGuildIds.Contains(x.GuildId) 
                                                  //&& x.Guild.CategoryGuilds.Any(cg => categoryIdsFromCategoryAndGuildIds.Contains(cg.CategoryId))
                                                  ));
            foreach (var guild in guildIds)
            {
                if (guild != null)
                    query = query.Concat(query.Where(x => x.CustomerPlaceInfoGuilds.Select(x => x.GuildId).ToList().Contains(guild.Value)));
            }
        }

        var userLanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        query = query.OrderBy(x => x.InsertDateTime);

        var paginationResult = await query.GenericPaginationAsync(request.Pagination);

        result.ListCount = paginationResult.ItemsCount;
        result.Data = await paginationResult.Query
                .Select(x => new CustomerForVisitorConstantRouteIraqDto
                {
                    CustomerFullName = x.UserInfo.FirstName + " " + x.UserInfo.LastName,
                    Address = x.Address,
                    FullRoute = x.Route.RouteTranslates.Any(rt => rt.LanguageId == userLanguageId)
                        ? x.Route.RouteTranslates.Single(rt => rt.LanguageId == userLanguageId).Name
                        : x.Route.Name
                          + " " + (x.Route.Area.AreaTranslates.Any(at => at.LanguageId == userLanguageId)
                              ? x.Route.Area.AreaTranslates.Single(ar => ar.LanguageId == userLanguageId).Name
                              : x.Route.Area.Name)
                          + " " +
                          (x.Route.Area.ProvinceCity.ProvinceCityTranslates.Any(ct => ct.LanguageId == userLanguageId)
                              ? x.Route.Area.ProvinceCity.ProvinceCityTranslates
                                  .Single(ct => ct.LanguageId == userLanguageId).Name
                              : x.Route.Area.ProvinceCity.Name)
                          + " " +
                          (x.Route.Area.ProvinceCity.Parent.ProvinceCityTranslates.Any(
                              pt => pt.LanguageId == userLanguageId)
                              ? x.Route.Area.ProvinceCity.Parent.ProvinceCityTranslates
                                  .Single(pt => pt.LanguageId == userLanguageId).Name
                              : x.Route.Area.ProvinceCity.Parent.Name)
                          + " " +
                          (x.Route.Area.ProvinceCity.Parent.Parent.ProvinceCityTranslates.Any(cot =>
                              cot.LanguageId == userLanguageId)
                              ? x.Route.Area.ProvinceCity.Parent.Parent.ProvinceCityTranslates
                                  .Single(cot => cot.LanguageId == userLanguageId).Name
                              : x.Route.Area.ProvinceCity.Parent.Parent.Name),
                    //Guild = x.Guild.GuildsTranslates.Any(gt => gt.LanguageId == LanguageId)
                    //    ? x.Guild.GuildsTranslates.Single(gt => gt.LanguageId == LanguageId).Name
                    //    : x.Guild.Name
                })
            .ToListAsync();

        return result;
    }
}