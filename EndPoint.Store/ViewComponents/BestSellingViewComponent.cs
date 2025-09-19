using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StoreProductModel;
using Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EndPoint.Store.ViewComponents;

public class BestSellingViewComponent : ViewComponent
{
    #region Constructor

    private readonly IStoreProductModelFacad _storeProductModelFacad;
    public BestSellingViewComponent(IStoreProductModelFacad storeProductModelFacad)
    {
        _storeProductModelFacad = storeProductModelFacad;
    }


    #endregion

    public IViewComponentResult Invoke(RequestStoreGetAllProductModelDto request)
    {
        //request.Page = request.Page == 0 ? 1 : request.Page;
        //request.PageSize = request.PageSize == 0 ? 9 : request.PageSize;
        string? strUserId = User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier);
        Guid? UserId = null;
        if (strUserId != null)
            UserId = Guid.Parse(strUserId);
        request.UserId = UserId;
        var result = _storeProductModelFacad.storeGetAllProductModelService.StoreGetAllProductModel(request);
        //ViewData["ListCount"] = result.ListCount;
        //var result = _productModelFacad.getProductModelForDetailsService.GetProductModelForDetails(request);
        return View("", result);
    }

    //public IViewComponentResult Invoke(ProductModelForStoreDto Products)
    //{
    //    //request.Page = request.Page == 0 ? 1 : request.Page;
    //    //request.PageSize = request.PageSize == 0 ? 9 : request.PageSize;
    //    //var result = _storeProductModelFacad.storeGetAllProductModelService.StoreGetAllProductModel(request);
    //    //ViewData["ListCount"] = result.ListCount;
    //    //var result = _productModelFacad.getProductModelForDetailsService.GetProductModelForDetails(request);
    //    return View("", Products);
    //}
}