using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class ShowProductsController : Controller
{
    public IActionResult Index(string MenuName)
    {
        return View();
    }
}