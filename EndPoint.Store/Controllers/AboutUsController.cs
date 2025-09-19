using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class AboutUsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}