using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.User;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class CheckOutController : Controller
{

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDataBaseContext _context;
    private readonly IStoreUserFacad _storeUserFacad;

    public CheckOutController(IHttpContextAccessor httpContextAccessor, IDataBaseContext context, IStoreUserFacad storeUserFacad)
    {
        _httpContextAccessor = httpContextAccessor;
        _context = context;
        _storeUserFacad = storeUserFacad;
    }

    public IActionResult Index()
    {
        //if (User.Identity.IsAuthenticated)
        //{
        //    List<string> lstAdditionalCode = new List<string>();
        //    Guid UserId = Guid.Parse("69DEF603-861A-4FDA-A470-6B5F9A2F4E7C");// User.Claims.FirstOrDefault();
        //    StoreGetProductModelInBascketWithUserIdDto Request = new StoreGetProductModelInBascketWithUserIdDto
        //    {
        //        UserId = UserId,
        //    };
        //    var Result = _storeProductModelFacad.storeGetProductModelInBascketWithUserIdService
        //        .StoreGetProductModelInBascketWithUserId(Request);
        //    if (Result.IsSuccess)
        //        return View(Result.Data);
        //}
        return View();

        //UserBascketFavoriteStoresDto BascketFavoriteStoreProductModels =
        //    _context.UserBascketFavoriteStores.Include(x => x.BascketFavoriteStoreProductModels).Where(x => x.UserInfoId == UserId)
        //    .Select(x => new UserBascketFavoriteStoresDto
        //    {
        //        Code = x.Code,
        //        lstPM = x.BascketFavoriteStoreProductModels.Select(PM => new BascketFavoriteStoreProductModelsDto
        //        {
        //            AdditionalCode = PM.ProductModelStock.ProductModel.AdditionalCode,
        //            Count = PM.Count,
        //            ProductModelId = PM.ProductModelStock.ProductModelId
        //        }).ToList(),
        //    }).FirstOrDefault();
        //if (BascketFavoriteStoreProductModels != null)
        //{
        //    foreach (var item in BascketFavoriteStoreProductModels.lstPM)
        //    {
        //        lstAdditionalCode.Add(item.AdditionalCode + "_" + item.Count);
        //    }
        //}

        //StoreGetProductModelInBascketWithAdditionalCodeDto Request = new StoreGetProductModelInBascketWithAdditionalCodeDto
        //{
        //    lstAdditionalCode = lstAdditionalCode
        //};
        //var Result = _storeProductModelFacad.storeGetProductModelInBascketWithAdditionalCodeService
        //     .StoreGetProductModelInBascketWithAdditionalCode(Request);
        //if (Result.IsSuccess)
        //    return View(Result.Data);
        //else return View();
    }

    [HttpPost]
    public IActionResult GetAllCheckout([FromBody] RequestGetAllCheckoutDto Request)
    {
        return ViewComponent("ViewCheckOut", Request.LangName);
    }
}

public class RequestGetAllCheckoutDto
{
    public string LangName { get; set; }
}