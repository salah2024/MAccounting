using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class ContactUsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}