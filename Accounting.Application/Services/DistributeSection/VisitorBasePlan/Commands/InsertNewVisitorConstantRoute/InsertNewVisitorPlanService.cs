using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DistributeSection.VisitorRoutes.Commands.InsertNewVisitorRoute;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Distribute;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DistributeSection.VisitorBasePlan.Commands.InsertNewVisitorConstantRoute;

public class InsertNewVisitorPlanService : IInsertNewVisitorPlaneService
{
    private readonly IDataBaseContext _context;
    private readonly IMapper _mapper;
    private readonly DateTime _now;
    private readonly Guid _userId;

    public InsertNewVisitorPlanService(
        IDataBaseContext context,
        IMapper mapper,
        IDateTimeService dateTimeService,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _mapper = mapper;
        _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
        _now = dateTimeService.GetDateTimeNow();
    }

    public async Task<ResultDto<ResultInsertNewVisitorPlanDto>> ExecuteAsync(CreateVisitorBasePlanFrm reqFrm)
    {
        var result = new ResultDto<ResultInsertNewVisitorPlanDto>();

        // ویزیتور
        var visitor = await _context.Users
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Include(x => x.UserInRoles)
            .SingleOrDefaultAsync(x => x.Id == reqFrm.VisitorId);

        if (visitor is null)
        {
            // ویزیتور یافت نشد
            result.Message = "Visitor wasn't found!";
            return result;
        }

        if (visitor.IsDeleted)
        {
            // ویزیتور حذف شده است
            result.Message = "Visitor is deleted!";
            return result;
        }

        if (!visitor.IsActive)
        {
            // ویزیتور فعال نیست
            result.Message = "Visitor is not active";
            return result;
        }

        // بررسی نقش ویزیتور
        if (visitor.UserInRoles.Any(x => x.RoleId == ConstantKeys.VisitorRoleId))
        {
            // کاربر وارد شده نقش ویزیتور ندارد
            result.Message = "User doesn't have visitor role";
            return result;
        }

        // آیدی مسیر هایی که ارسال کرده است
        // این آیدی ها میتوانند هم آیدی مسیر باشند هم آیدی منطقه و هم آیدی کشور استان و شهرستان
        var routeIds = reqFrm.Routes.Select(x => x.RouteId).ToList();

        // از تعداد آیدی های که ارسال کرده است چه تعداد کشور استان شهرستان در پایگاده داده وجود دارد
        var routesFromCountriesProvincesCities =
            await _context.ProvinceCities.Where(x => routeIds.Contains(x.ID))
                .Select(x => new
                {
                    x.ID,
                    x.ParentId,
                    CountryId = x.Parent.ParentId
                })
                .ToListAsync();

        // از تعداد آیدی های که ارسال کرده است چه تعداد منطقه در پایگاده داده وجود دارد
        var routesFromAreas =
            await _context.Areas.Where(x => routeIds.Contains(x.ID))
                .Select(x => x.ID)
                .ToListAsync();

        // از تعداد آیدی های که ارسال کرده است چه تعداد مسیر در پایگاده داده وجود دارد
        var routesFromRoutes =
            await _context.Routes.Where(x => routeIds.Contains(x.ID))
                .Select(x => x.ID)
                .ToListAsync();

        // برای مثال 5 مسیر ارسال کرده است باید به همین تعداد هم داخل پایگاه داده، مسیر وجود داشته باشد
        if (routeIds.Count != routesFromCountriesProvincesCities.Count + routesFromAreas.Count + routesFromRoutes.Count)
        {
            result.Message = ConstantKeys.GeneralError;
            return result;
        }

        var visitorBasePlanToAdd = _mapper.Map<clsVisitorBasePlan>(reqFrm);
        visitorBasePlanToAdd.CreatorId = _userId;
        visitorBasePlanToAdd.FinancialYearId = ConstantKeys.CurrentFinancialYear.ID;
        foreach (var visitorBasePlanRoute in reqFrm.Routes)
        {
            var visitorBasePlanRouteToAdd = new clsVisitorBasePlanRoute
            {
                InsertDateTime = _now,
                CreatorId = _userId,
                IsActive = true
            };

            // روت آمده یا کشور است یا استان یا شهرستان
            var routeFromCountriesProvincesCities =
                routesFromCountriesProvincesCities.SingleOrDefault(x => x.ID == visitorBasePlanRoute.RouteId);
            if (routeFromCountriesProvincesCities != null)
            {
                // todo: Country, Province, City
            }
            else if (routesFromAreas.Any(x => x == visitorBasePlanRoute.RouteId))
            {
                // روت آمده منطقه است
                visitorBasePlanRouteToAdd.AreaId = visitorBasePlanRoute.RouteId;
            }
            else
            {
                // روت آمده روت است
                visitorBasePlanRouteToAdd.RouteId = visitorBasePlanRoute.RouteId;
            }

            // آیا تمامی اصناف و دسته بندی ها برای این مسیر انتخاب شده است
            // در اصل یعنی هیچ رکوردی داخل اصناف و دسته بندی نیست
            if (visitorBasePlanRoute.CustomGuildAndCategories
                .Where(x => x.GuildId == null)
                .Any(x => x.CategoryId == null))
            {
                // زمانیکه تمامی اصناف و دسته بندی ها برای یک مسیر انتخاب میکنیم نباید هیچ رکوردی در داخل
                // اصناف و دسته بندی های این مسیر وجود داشته باشد
                if (visitorBasePlanRoute.CustomGuildAndCategories.Any())
                {
                    result.Message = "Custom guilds and categories must not have any records!";
                    return result;
                }
            }

            // رکورد هایی که فقط دسته بندی هستند
            var categoryIds = visitorBasePlanRoute.CustomGuildAndCategories
                .Where(x => x.GuildId == null)
                .Select(x => x.CategoryId).ToList();

            // مقایسه تعداد دسته بندی آمده با همان تعداد داخل پایگاه داده
            if (await _context.Categories
                    .Where(x => x.IsActive)
                    .Where(x => categoryIds.Contains(x.ID)).CountAsync() != categoryIds.Count)
            {
                result.Message = "Category was not found!";
                return result;
            }

            // رکورد هایی که فقط صنف هستند
            var guildIds = visitorBasePlanRoute.CustomGuildAndCategories
                .Where(x => x.CategoryId == null)
                //.Select(x => x.CategoryId).ToList();//اشتباه پیام بجای صنف دسته بندی را گذاشته است
                .Select(x => x.GuildId).ToList();

            // مقایسه تعداد صنف آمده با همان تعداد داخل پایگاه داده
            if (await _context.Guilds
                    //.Where(x => guildIds.Contains(x.ID)).CountAsync() != categoryIds.Count)//اشتباه پیام بجای صنف دسته بندی را گذاشته است
                    .Where(x => guildIds.Contains(x.ID)).CountAsync() != guildIds.Count)
            {
                result.Message = "Guild was not found!";
                return result;
            }

            if (visitorBasePlanRoute.CustomGuildAndCategories
                .Any(x => x.CategoryId != null || x.GuildId != null))
            {
                foreach (var customGuildAndCategory in visitorBasePlanRoute.CustomGuildAndCategories)
                {
                    var customGuildAndCategoryToAdd = new clsVisitorBasePlanRouteCustomGuildAndCategory();
                    if (customGuildAndCategoryToAdd.CategoryId == null)
                    {
                        customGuildAndCategoryToAdd.GuildId = customGuildAndCategory.GuildId;
                    }
                    else
                    {
                        customGuildAndCategoryToAdd.CategoryId = customGuildAndCategory.CategoryId;
                    }
                    visitorBasePlanRouteToAdd.CustomGuildsAndCategories.Add(customGuildAndCategoryToAdd);
                }
            }

            visitorBasePlanToAdd.Routes.Add(visitorBasePlanRouteToAdd);
        }

        _context.VisitorBasePlans.Add(visitorBasePlanToAdd);
        await _context.SaveChangesAsync();
        result.IsSuccess = true;
        result.Message = ConstantKeys.InsertDoneSuccessfully;
        result.Data = new ResultInsertNewVisitorPlanDto
        {
            VisitorPlanId = visitorBasePlanToAdd.ID
        };
        return result;
    }
}