using Accounting.Application.Services.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class ShowProductDetailsController : Controller
{
    public ShowProductDetailsController()
    {
    }
    public IActionResult Index()
    {
        return View();
        //RequestGetProductModelWithAdditionalCodeDto request = new RequestGetProductModelWithAdditionalCodeDto
        //{
        //    AdditionalCode = AdditionalCode,
        //    LangName = Lang
        //};
    }

    [HttpPost]
    public IActionResult ShowDetails([FromBody] RequestGetProductModelWithAdditionalCodeDto Request)
    {
        return ViewComponent("ProductDetails", Request);
    }
}