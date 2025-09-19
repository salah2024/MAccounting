using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StoreProductModel;
using Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Dto;

namespace EndPoint.Store.ViewComponents;

public class ViewCartViewComponent : ViewComponent
{
    private readonly IStoreProductModelFacad _storeProductModelFacad;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDataBaseContext _context;

    public ViewCartViewComponent(IStoreProductModelFacad storeProductModelFacad,
        IHttpContextAccessor httpContextAccessor, IDataBaseContext context)
    {
        _storeProductModelFacad = storeProductModelFacad;
        _httpContextAccessor = httpContextAccessor;
        _context = context;
    }

    public IViewComponentResult Invoke(ViewCartDto viewCart)
    {

        List<string> lstAdditionalCode = new List<string>();
        bool IsUserLogined = User.Identity.IsAuthenticated;
        if (!IsUserLogined)
        {
            //var CurrentCookie = _httpContextAccessor.HttpContext.Request.Cookies["ProductBascket"];
            //if (CurrentCookie != null)
            //{
            //    string[] CookieSplit = CurrentCookie.Split(',');
            //    for (int i = 0; i <= CookieSplit.Length - 1; i++)
            //    {
            //        string[] ItemSplit = CookieSplit[i].Split('_');
            //        if (ItemSplit[0].Trim().ToString() != "")
            //        {
            //            lstAdditionalCode.Add(CookieSplit[i].Trim().ToString());
            //        };
            //    }
            //}
        }
        else
        {
            Guid UserId = Guid.Parse(User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier));
            //Guid.Parse("69DEF603-861A-4FDA-A470-6B5F9A2F4E7C");// 
            StoreGetProductModelInBascketWithUserIdDto Request = new StoreGetProductModelInBascketWithUserIdDto
            {
                UserId = UserId,
                LangName = viewCart.LangName
            };
            var Result = _storeProductModelFacad.storeGetProductModelInBascketWithUserIdService
                .StoreGetProductModelInBascketWithUserId(Request);
            if (Result.IsSuccess)
                return View("", Result);

            //UserBascketFavoriteStoresDto BascketFavoriteStoreProductModels =
            //    _context.UserBascketFavoriteStores.Include(x => x.BascketFavoriteStoreProductModels)
            //    .Where(x => x.UserInfoId == UserId)
            //    .Select(x => new UserBascketFavoriteStoresDto
            //    {
            //        Code = x.Code,
            //        lstPM = x.BascketFavoriteStoreProductModels.Select(PM => new ProductModelForStoreSaveOrderDto
            //        {
            //            ProductDate=PM.ProductModelStock.ProductDate,
            //            ExpireDate=PM.ProductModelStock.ExpireDate,
            //            AdditionalCode = PM.ProductModelStock.ProductModel.AdditionalCode,
            //            Count = PM.Count,
            //            ProductModelId = PM.ProductModelStock.ProductModelId,
            //            lstPropertySubPropertyIdsForPMSFIds=
            //                PM.ProductModelStock.ProductModelStockPropertySubProperties.Select(x=>x.ID).ToList()
            //        }).ToList(),
            //    }).FirstOrDefault();
            //if (BascketFavoriteStoreProductModels != null)
            //{
            //    foreach (var item in BascketFavoriteStoreProductModels.lstPM)
            //    {
            //        lstAdditionalCode.Add(item.AdditionalCode + "_" + item.Count);
            //    }
            //}
        }

        //StoreGetProductModelInBascketWithAdditionalCodeDto Request = new StoreGetProductModelInBascketWithAdditionalCodeDto
        //{
        //    lstAdditionalCode = lstAdditionalCode
        //};
        //var Result = _storeProductModelFacad.storeGetProductModelInBascketWithAdditionalCodeService
        //     .StoreGetProductModelInBascketWithAdditionalCode(Request);
        //if (Result.IsSuccess)
        //    return View("", Result.Data);
        return View("");
    }
}

public class ViewCartDto
{
    public string LangName { get; set; }
}