using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StoreProductModel;
using Accounting.Application.Services.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.ViewComponents;

public class ProductDetailsViewComponent:ViewComponent
{
    private readonly IStoreProductModelFacad _storeProductModelFacad;
    public ProductDetailsViewComponent(IStoreProductModelFacad storeProductModelFacad)
    {
        _storeProductModelFacad = storeProductModelFacad;
    }

    public IViewComponentResult Invoke(RequestGetProductModelWithAdditionalCodeDto request)
    {
        ResultDto<ResultGetProductModelWithAdditionalCodeDto> Result = _storeProductModelFacad
            .storeGetProductModelWithAdditionalCodeService.StoreGetProductModelAdditionalCode(request);
        if (Result.Data != null)
        {
            return View(Result);
        }
        else
            return View("Error404");
    }
}