using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Brand;
using Accounting.Application.Services.Store.Brand.Queries.GetAllBrandForStore;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.ViewComponents;

public class ViewBrandForListOrder:ViewComponent
{
    private readonly IBrandFacad _brandFacad;
    public ViewBrandForListOrder(IBrandFacad brandFacad)
    {
        _brandFacad = brandFacad;
    }
    public IViewComponentResult Invoke(AllBrandForStoreDto Request)
    {
        var Result = _brandFacad.getAllBrandForStoreService.GetAllBrandForStore();
        List<ResultGetAllBrandForStoreDto> lstBrands = new List<ResultGetAllBrandForStoreDto>();
        if (Result.IsSuccess)
        {
            lstBrands = Result.Data;
        }
        return View("", lstBrands);
    }
}