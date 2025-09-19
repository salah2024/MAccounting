using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StoreProductModel;
using Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EndPoint.Store.ViewComponents;

public class ShowProductModelForOrderListingViewComponent:ViewComponent
{
    private readonly IStoreProductModelFacad _storeProductModelFacad;
    public ShowProductModelForOrderListingViewComponent(IStoreProductModelFacad storeProductModelFacad)
    {
        _storeProductModelFacad = storeProductModelFacad;
    }

    public IViewComponentResult Invoke(RequestStoreGetAllProductModelDto request)
    {
        string? strUserId = User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier);
        Guid? UserId = null;
        if (strUserId != null)
            UserId = Guid.Parse(strUserId);
        request.UserId = UserId;
        var result = _storeProductModelFacad.storeGetAllProductModelService.StoreGetAllProductModel(request);
        return View("", result);
    }
}