using Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Category;
using Accounting.Application.Interface.OtherSection.FacadPattern.Routing;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.DistributeSection.VisitorBasePlan.Forms;
using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategoriesForCombo;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildsForCombo;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace EndPoint.Accounting.Areas.Distribute;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class VisitorBasePlanController : ControllerBase
{
    private readonly IVisitorPlanFacad _visitorPlanFacad;
    private readonly IVisitorBasePlanFacade _visitorBasePlanFacade;
    private readonly IProvinceCityFacad _provinceCityFacad;
    private readonly IMemoryCache _memoryCache;
    private readonly IGuildsFacad _guildsFacad;
    private readonly ICategoryFacad _categoryFacad;
    private readonly ICustomerPlaceInfoFacad _customerPlaceInfoFacad;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public VisitorBasePlanController(
        IVisitorPlanFacad visitorRoutesFacad,
        IProvinceCityFacad provinceCityFacad,
        IMemoryCache memoryCache,
        IGuildsFacad guildsFacad,
        ICategoryFacad categoryFacad,
        ICustomerPlaceInfoFacad customerPlaceInfoFacad,
        IVisitorBasePlanFacade visitorBasePlanFacade,
        IHttpContextAccessor httpContextAccessor)
    {
        _visitorPlanFacad = visitorRoutesFacad;
        _provinceCityFacad = provinceCityFacad;
        _memoryCache = memoryCache;
        _guildsFacad = guildsFacad;
        _categoryFacad = categoryFacad;
        _customerPlaceInfoFacad = customerPlaceInfoFacad;
        _visitorBasePlanFacade = visitorBasePlanFacade;
        _httpContextAccessor = httpContextAccessor;
    }

    [HttpGet]
    public IActionResult GetDataForAddNewVisitorPlan()
    {
        return Ok();
    }


    [HttpPost]
    [Route("CreateVisitorBasePlan")]
    public async Task<IActionResult> CreateVisitorBasePlan(CreateVisitorBasePlanFrm request)
    {
        var result = await _visitorPlanFacad.InsertNewVisitorPlanService.ExecuteAsync(request);
        return Ok(result);
    }


    [HttpPut]
    [Route("UpdateVisitorBasePlan")]
    public async Task<IActionResult> UpdateVisitorBasePlan(UpdateVisitorConstantRouteFrm request)
    {
        var result = await _visitorPlanFacad.UpdateVisitorPlaneService.ExecuteAsync(request);
        return new JsonResult(result);
    }


    [HttpGet]
    [Route("GetAllCountryDistributeVisitorBasePlan")]
    public IActionResult GetAllCountryDistributeVisitorBasePlan()
    {

        var result = _visitorBasePlanFacade.getAllCountryService.GetAllCountry();
        return new JsonResult(result);
    }

    [HttpGet]
    [Route("GetAllRoutesForInsertVisitorPlan")]
    public IActionResult GetAllRoutesForInsertVisitorPlan()
    {

        var result = _visitorBasePlanFacade.getAllRoutesForInsertVisitorPlanService.GetAllRoutesForInsertVisitorPlan();
        return new JsonResult(result);
    }

    //[HttpGet]
    //public async Task<IActionResult> GetAllRoutesInTree()
    //{
    //    var userLanguageId = HttpContext.GetUserLanguageIdFromToken();
    //    if (!_memoryCache.TryGetValue(ConstantKeys.MemoryCacheConstants.AllRoutesInTree + userLanguageId, out var result))
    //    {
    //        var memoryCacheOptions = new MemoryCacheEntryOptions()
    //            .SetAbsoluteExpiration(TimeSpan.FromDays(1));
    //        result = await _provinceCityFacad.GetCountriesProvincesCitiesInTreeService.ExecuteAsync(userLanguageId);
    //        _memoryCache.Set(ConstantKeys.MemoryCacheConstants.AllRoutesInTree + userLanguageId, result, memoryCacheOptions);
    //    }
    //    return Ok(result);
    //}

    [HttpPost]
    [Route("GetAllGuildsForComboVisitorBasePlan")]
    public async Task<IActionResult> GetAllGuildsForComboVisitorBasePlan(RequestGetAllGuildsForComboDto request)
    {
        var result = await _guildsFacad.GetAllGuildsForComboService.ExecuteAsync(request);
        return Ok(result);
    }

    [HttpPost]
    [Route("GetAllCategoriesForComboVisitorBasePlan")]
    public async Task<IActionResult> GetAllCategoriesForComboVisitorBasePlan(RequestGetAllCategoriesForComboDto request)
    {
        var result = await _categoryFacad.GetAllCategoriesForComboService.ExecuteAsync(request);
        return Ok(result);
    }

    ///// <summary>
    ///// در بخش ایجاد برنامه های ویزیتور
    ///// گرفتن مغازه هایی که یک ویزیتور باید به آنها سر بزند
    ///// بر اساس مسیر، صنف و استنثناء های این موارد
    ///// </summary>
    ///// <param name="request"></param>
    ///// <returns></returns>
    //[HttpGet]
    //public async Task<IActionResult> GetAllVisitorPlaceInfo([FromQuery] RequestGetAllVisitorPlaceInfoForVisitorConstantRouteDto request)
    //{
    //    var result = await _customerPlaceInfoFacad
    //        .GetAllVisitorPlaceInfoForVisitorPlan
    //        .ExecuteAsync(request);
    //    return Ok(result);
    //}
}