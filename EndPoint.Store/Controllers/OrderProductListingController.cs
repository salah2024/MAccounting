using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class OrderProductListingController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}