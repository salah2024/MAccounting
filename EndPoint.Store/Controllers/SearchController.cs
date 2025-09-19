using Accounting.Application.Services.Store.Search.Queries.StoreGetAllCategoriesWithName;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class SearchController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult GetCategoriesInSearch([FromBody] RequestStoreGetAllCategoriesOrProductsWithNameDto Request)
    {
        return ViewComponent("Search",Request);
    }
}