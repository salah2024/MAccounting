using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Search;
using Accounting.Application.Services.Store.Search.Queries.StoreGetAllCategoriesWithName;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.ViewComponents;

public class SearchViewComponent:ViewComponent
{
    private readonly IStoreSearchFacad _storeSearchFacad;
    public SearchViewComponent(IStoreSearchFacad storeSearchFacad)
    {
        _storeSearchFacad=storeSearchFacad;
    }

    public IViewComponentResult Invoke(RequestStoreGetAllCategoriesOrProductsWithNameDto Request)
    {
        var result = _storeSearchFacad.storeGetAllCategoriesWithNameService.StoreGetAllCategoriesWithName(Request);
        var result2 = _storeSearchFacad.storeGetAllProductModelsWithNameService.StoreGetAllProductModelsWithName(Request);

        return View("", new ResultStoreGetAllDataWithNameDto
        {
            lstCategories = result.Data,
            lstProducts = result2.Data,
        });
    }
}