using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StoreProductModel;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.User;
using Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;
using Accounting.Application.Services.Store.User.Queries.GetUserAddressWithUserId;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Accounting.Common.IdentityToolkit;

namespace EndPoint.Store.ViewComponents;

public class ViewCheckOutViewComponent:ViewComponent
{
    private readonly IStoreProductModelFacad _storeProductModelFacad;
    private readonly IStoreUserFacad _storeUserFacad;
    public ViewCheckOutViewComponent(IStoreProductModelFacad storeProductModelFacad, IStoreUserFacad storeUserFacad)
    {
        _storeProductModelFacad = storeProductModelFacad;
        _storeUserFacad=storeUserFacad;
    }

    public IViewComponentResult Invoke(string LangName)
    {
        if (User.Identity.IsAuthenticated)
        {
            List<string> lstAdditionalCode = new List<string>();
            Guid UserId = Guid.Parse(User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier));
            StoreGetProductModelInBascketWithUserIdDto Request = new StoreGetProductModelInBascketWithUserIdDto
            {
                UserId = UserId,
                LangName = LangName
            };
            var Result = _storeProductModelFacad.storeGetProductModelInBascketWithUserIdService
                .StoreGetProductModelInBascketWithUserId(Request);
            RequestGetUserAddressWithUserIdDto Request1 = new RequestGetUserAddressWithUserIdDto
            {
                UserId = UserId,
            };
            var Result2 = _storeUserFacad.getUserAddressWithUserIdService.GetUserAddressWithUserId(Request1);
            var a = new
            {
                Result1= Result.Data,
                Result2 = Result2.Data
            };
            if (Result.IsSuccess)
                return View(a);
        }
        return View();
    }
}