using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StoreProductModel;
using Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.ViewComponents;

public class SpecialSellViewComponent:ViewComponent
{
    private readonly IStoreProductModelFacad _storeProductModelFacad;
    public SpecialSellViewComponent(IStoreProductModelFacad storeProductModelFacad)
    {
        _storeProductModelFacad = storeProductModelFacad;
    }

    public IViewComponentResult Invoke(RequestStoreGetAllProductModelDto request)
    {
        var result = _storeProductModelFacad.storeGetAllProductModelService.StoreGetAllProductModel(request);
        return View("",result);
    }
}