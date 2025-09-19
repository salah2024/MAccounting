using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Category;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class CategoryController : Controller
{
    private readonly IStoreCategoryFacad _categoryFacad;
    public CategoryController(IStoreCategoryFacad categoryFacad)
    {
        _categoryFacad = categoryFacad;
    }
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult GetAllCategory([FromBody] AllCategoryForTreeDto Request)
    {
        var result = _categoryFacad.getAllCategoryForTreeService.GetAllCategoryForTree(Request);
        if (result.IsSuccess)
        {
            return new JsonResult(result.Data);
        }
        return View("");
        //return ViewComponent("Category", Request);
    }
}