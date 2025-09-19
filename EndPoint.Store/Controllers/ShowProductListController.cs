using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class ShowProductListController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}