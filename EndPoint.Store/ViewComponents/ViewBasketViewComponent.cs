using Accounting.Application.Interface.OtherSection.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Accounting.Common.IdentityToolkit;

namespace EndPoint.Store.ViewComponents;

public class ViewBasketViewComponent : ViewComponent
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDataBaseContext _context;

    public ViewBasketViewComponent(IHttpContextAccessor httpContextAccessor, IDataBaseContext context)
    {
        _httpContextAccessor = httpContextAccessor;
        _context = context;
    }

    public IViewComponentResult Invoke()
    {
        bool IsUserLogined = User.Identity.IsAuthenticated;
        long Count = 0;
        if (!IsUserLogined)
        {
            //var CurrentCookie = _httpContextAccessor.HttpContext.Request.Cookies["ProductBascket"];
            //if (CurrentCookie != null)
            //{
            //    string[] CookieSplit = CurrentCookie.Split(',');
            //    for (int i = 0; i <= CookieSplit.Length - 1; i++)
            //    {
            //        string[] ItemSplit = CookieSplit[i].Split('_');
            //        Count += long.Parse(ItemSplit[0].Trim().ToString() != "" ? ItemSplit[1].Trim().ToString() : "0");
            //    }
            //}
        }
        else
        {
            Guid UserId = Guid.Parse(User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier));//Guid.Parse("69DEF603-861A-4FDA-A470-6B5F9A2F4E7C");// User.Claims.FirstOrDefault();
            UserBascketFavoriteStoresForBasketCountDto BascketFavoriteStoreProductModels =
                _context.UserBascketFavoriteStores.Include(x => x.BascketFavoriteStoreProductModels)
                    .Where(x => x.UserInfoId == UserId && x.Confirm==false)
                    .Select(x => new UserBascketFavoriteStoresForBasketCountDto
                    {
                        Code = x.Code,
                        lstPM = x.BascketFavoriteStoreProductModels.Select(PM => new BascketFavoriteStoreProductModelsForBasketCountDto
                        {
                            Count = PM.Count,
                        }).ToList(),
                    }).FirstOrDefault();
            if (BascketFavoriteStoreProductModels != null)
            {
                foreach (var item in BascketFavoriteStoreProductModels.lstPM)
                {
                    Count++;
                }
            }
        }
        ViewData["BascketCount"] = Count;
        return View("");
    }
}

public class UserBascketFavoriteStoresForBasketCountDto
{
    public string Code { get; set; }
    public List<BascketFavoriteStoreProductModelsForBasketCountDto> lstPM { get; set; }
}

public class BascketFavoriteStoreProductModelsForBasketCountDto
{
    public string AdditionalCode { get; set; }
    public long Count { get; set; }
}