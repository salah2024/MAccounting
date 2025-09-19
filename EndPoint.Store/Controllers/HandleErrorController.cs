using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class HandleErrorController : Controller
{
    [Route(nameof(Error404))]
    public IActionResult Error404()
    {
        return View("Error404");
    }
}