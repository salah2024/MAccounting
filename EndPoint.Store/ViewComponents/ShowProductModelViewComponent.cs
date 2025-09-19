using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StoreProductModel;
using Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.ViewComponents;

public class ShowProductModelViewComponent:ViewComponent
{
    private readonly IStoreProductModelFacad _storeProductModelFacad;
    public ShowProductModelViewComponent(IStoreProductModelFacad storeProductModelFacad)
    {
        _storeProductModelFacad = storeProductModelFacad;
    }

    public IViewComponentResult Invoke(RequestStoreGetAllProductModelDto request)
    {
        var result = _storeProductModelFacad.storeGetAllProductModelService.StoreGetAllProductModel(request);
        return View("", result);
    }
}