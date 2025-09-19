using Accounting.Application.Services.Store.SellFactor.Forms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;
[Authorize]
public class CartController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}

public class UserBascketFavoriteStoresDto
{
    public Guid Id { get; set; }
    public string Code { get; set; }
    public List<ProductModelForStoreSaveOrderDto> lstPM { get; set; }
}

public class BascketFavoriteStoreProductModelsDto
{
    public string AdditionalCode { get; set; }
    public Guid ProductModelStockId { get; set; }
    public long Count { get; set; }
    public DateTime ExpireDate { get; set; }
}