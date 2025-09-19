using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Category;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.ViewComponents;

public class CategoryViewComponent:ViewComponent
{
    private readonly IStoreCategoryFacad _categoryFacad;
    public CategoryViewComponent(IStoreCategoryFacad categoryFacad)
    {
        _categoryFacad=categoryFacad;
    }

    public IViewComponentResult Invoke(AllCategoryForTreeDto request)
    {
        var result = _categoryFacad.getAllCategoryForTreeService.GetAllCategoryForTree(request);
        if (result.IsSuccess)
        {
            return View("",result.Data);
        }
        return View("");
    }
}