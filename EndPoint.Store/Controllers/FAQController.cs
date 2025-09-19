using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class FAQController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}