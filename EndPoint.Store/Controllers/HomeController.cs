using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Language;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StoreProductModel;
using Accounting.Application.Services.Store.BascketFavorite.Commands.InsertNewUserBascket;
using Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;
using Accounting.Application.Services.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;
using Accounting.Application.Services.Store.SellFactor.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.Store.BascketFavorite;
using EndPoint.Store.Models;
using EndPoint.Store.ViewComponents;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.User;
using Microsoft.AspNetCore.Authorization;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.TabsContent;
using Accounting.Application.Services.Store.Language.Queries.StoreGetTranslateKeyWithLanguageName;
using Accounting.Application.Services.Store.Brand.Queries.GetAllBrandForStore;
using System.Security.Claims;
using Accounting.Application.Services.Store.User.Commands.StoreInsertUserAddress;
using Accounting.Common.IdentityToolkit;
using Accounting.Application.Services.Store.Guild.Queries.GetAllGuildsForStore;
using SixLabors.ImageSharp.ColorSpaces;

namespace EndPoint.Store.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDataBaseContext _context;
    private readonly IStoreProductModelFacad _storeProductModelFacad;
    private readonly IStoreLanguageFacad _storeLanguageFacad;
    private readonly IApplicationUserManager _applicationUserManager;
    private readonly IStoreUserFacad _storeUserFacad;
    private readonly ITabsContentFacad _tabsContentFacad;

    public HomeController(
        ILogger<HomeController> logger,
        IHttpContextAccessor httpContextAccessor,
        IDataBaseContext context,
        IStoreProductModelFacad storeProductModelFacad,
        IStoreLanguageFacad storeLanguageFacad,
        IApplicationUserManager applicationUserManager,
        IStoreUserFacad storeUserFacad,
        ITabsContentFacad tabsContentFacad)
    {
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
        _context = context;
        _storeProductModelFacad = storeProductModelFacad;
        _storeLanguageFacad = storeLanguageFacad;
        _applicationUserManager = applicationUserManager;
        _storeUserFacad = storeUserFacad;
        _tabsContentFacad = tabsContentFacad;
    }

    [Authorize]
    [Route(nameof(TestAuthorize))]
    public IActionResult TestAuthorize()
    {
        return Content("Hello world!");
    }

    public async Task<IActionResult> Index()
    {
        var customerClaim = User.FindFirst("Test")?.Value;

        var TabsContent = _tabsContentFacad.storeGetAllTabsContentService.StoreGetAllTabsContent();
        if (TabsContent.IsSuccess)
        {
            return View(TabsContent.Data);
        }
        else
            return View();
    }

    [HttpPost]
    public IActionResult GetAllMenu([FromBody] GetAllMenuForStoreInVCDto Request)
    {
        return ViewComponent("Menu", Request);
    }

    [HttpPost]
    public IActionResult GetAllBrand([FromBody] AllBrandForStoreDto Request)
    {
        return ViewComponent("ViewBrand", Request);
    }

    [HttpPost]
    public IActionResult GetAllGuild([FromBody] AllGuildForStoreDto Request)
    {
        return ViewComponent("ViewGuild", Request);
    }

    [HttpPost]
    public IActionResult GetAllBrandForListOrder([FromBody] AllBrandForStoreDto Request)
    {
        return ViewComponent("ViewBrandForListOrder", Request);
    }

    [HttpPost]
    public IActionResult IndexVC([FromBody] RequestStoreGetAllProductModelDto Request)
    {
        return ViewComponent("BestSelling", Request);
    }

    [HttpPost]
    public IActionResult TodaySpecialProduct([FromBody] RequestStoreGetAllProductModelDto Request)
    {
        return ViewComponent("TodaySpecialProduct", Request);
    }
    [HttpPost]
    public IActionResult SpecialSell([FromBody] RequestStoreGetAllProductModelDto Request)
    {
        return ViewComponent("SpecialSell", Request);
    }

    [HttpPost]
    public IActionResult ShowProductModelList([FromBody] RequestStoreGetAllProductModelDto Request)
    {
        return ViewComponent("ShowProductModel", Request);
    }

    [HttpPost]
    public IActionResult ShowProductModelForOrderListing([FromBody] RequestStoreGetAllProductModelDto Request)
    {
        return ViewComponent("ShowProductModelForOrderListing", Request);
    }

    [HttpPost]
    public IActionResult GetTranslate([FromBody] RequestGetTranslateKeyWithLanguageNameDto Request)
    {
        var Result = _storeLanguageFacad.storeGetTranslateKeyWithLanguageNameService.StoreGetTranslateKeyWithLanguageName(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    public IActionResult GetAllCountryProvinceCityAreaRoute([FromBody] RequestGetAllCountryProvinceCityAreaRouteDto Request)
    {
        var Result = _storeUserFacad.storeGetAllCountryProvinceCityAreaRouteService.GetAllCountryProvinceCityAreaRoute();
        if (Result.IsSuccess)
        {
            return new JsonResult(Result.Data);
        }
        else
            return new JsonResult(false);
    }

    [HttpPost]
    public IActionResult SaveUserAddress([FromBody] RequestSaveUserAddressDto Request)
    {
        bool IsUserLogined = User.Identity.IsAuthenticated;
        if (!IsUserLogined)
        {
            return new JsonResult(false);
        }
        else
        {
            if (Request.Tel != "" && Request.PostalCode != "")
            {
                Guid UserId = Guid.Parse(User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier));
                Request.UserId = UserId;
                var Result = _storeUserFacad.storeInsertUserAddressService.InsertUserAddress(Request);
                if (Result.IsSuccess)
                    return new JsonResult(Result.Data);
                else
                    return new JsonResult(false);
            }
            else
                return new JsonResult(false);
        }
    }

    private long CalculateUnitCount(List<UnitForPMAddToBasketDto> lstUnit, int Level)
    {
        long Count = 1;
        bool blnCheck = false;
        for (int i = lstUnit.Count - 1; i >= 1; i--)
        {
            if (!blnCheck)
            {
                if (lstUnit[i].Level == Level)
                {
                    blnCheck = true;
                }
            }

            if (blnCheck)
                Count *= (lstUnit[i].Count == 0 ? 1 : lstUnit[i].Count);
        }
        return Count;
    }

    [HttpPost]
    public IActionResult AddProductModelToCookie([FromBody] RequestProductModelToCookieDto Request)
    {
        bool IsUserLogined = User.Identity.IsAuthenticated;
        if (!IsUserLogined)
        {
            //var CurrentCookie = _httpContextAccessor.HttpContext.Request.Cookies["ProductBascket"];
            //string strCurrentCookie = "";
            //if (CurrentCookie != null)
            //{
            //    string[] CookieSplit = CurrentCookie.Split(',');
            //    bool blnFind = false;
            //    for (int i = 0; i <= CookieSplit.Length - 1; i++)
            //    {
            //        if (CookieSplit[i].Trim() != "")
            //        {
            //            string[] ItemSplit = CookieSplit[i].Split('_');
            //            if (Request.ProductModelAdditionalCode == ItemSplit[0])
            //            {
            //                blnFind = true;
            //                ItemSplit[1] = (long.Parse(ItemSplit[1].ToString()) + long.Parse(Request.UnitCount.ToString())).ToString();
            //                strCurrentCookie += ItemSplit[0] + "_" + ItemSplit[1] + ",";
            //            }
            //            else
            //            {
            //                strCurrentCookie += ItemSplit[0] + "_" + ItemSplit[1] + ",";
            //            }
            //        }
            //    }
            //    if (!blnFind)
            //    {
            //        strCurrentCookie += Request.ProductModelAdditionalCode + "_" + Request.UnitCount + ",";
            //    }
            //}
            //else
            //    strCurrentCookie = Request.ProductModelAdditionalCode + "_" + Request.UnitCount + ",";
            //CookieOptions option = new CookieOptions();
            //option.Expires = DateTime.Now.AddDays(15);
            //Response.Cookies.Append("ProductBascket", strCurrentCookie + ",", option);
        }
        else
        {
            Guid UserId = Guid.Parse(User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier)); //Guid.Parse("69DEF603-861A-4FDA-A470-6B5F9A2F4E7C");// User.Claims.FirstOrDefault();
            var CurrentUserBascket = _context.UserBascketFavoriteStores
                .FirstOrDefault(x => x.UserInfoId == UserId && x.Type == 1 && x.Confirm == false);

            ProductModelUnitForPMAddToBasketDto ProductModel = _context.ProductModels.Include(x => x.ProductModelUnits)
                .Where(x => x.AdditionalCode == Request.ProductModelAdditionalCode)
                .Select(PM => new ProductModelUnitForPMAddToBasketDto
                {
                    ProductModelId = PM.ID,
                    lstProductModelUnits = PM.ProductModelUnits.Where(x => x.IsActive == true)
                        .Select(Units => new UnitForPMAddToBasketDto
                        {
                            Count = Units.Count,
                            Level = Units.Level,
                            UnitId = Units.UnitId,
                            UnitName = Units.BaseInfo.Name
                        }).OrderBy(xx => xx.Level).ToList()
                }).FirstOrDefault();
            long lngCount = 0;
            string[] strUnitCount = Request.UnitCount.Split(',');
            foreach (var Unit in ProductModel.lstProductModelUnits)
            {
                foreach (var item in strUnitCount)
                {
                    if (item != "")
                    {
                        string[] str = item.Split('_');
                        if (str[1] != "0")
                        {
                            if (str[0] == Unit.UnitName)
                            {
                                lngCount += long.Parse(str[1]) * CalculateUnitCount(ProductModel.lstProductModelUnits, Unit.Level);
                            }
                        }
                    }
                }
            }

            Guid ProductModelId = ProductModel.ProductModelId;
            Guid UserBascketId = new Guid();
            if (CurrentUserBascket == null)
            {
                long lngCode = 0;
                var UserBasket = _context.UserBascketFavoriteStores.Where(x => x.Type == 1).OrderByDescending(x => x.Code).FirstOrDefault();
                if (UserBasket != null)
                {
                    lngCode = long.Parse(UserBasket.Code) + 1;
                }
                else
                    lngCode = 1;
                UserBascketId = Guid.NewGuid();

                clsUserBascketFavoriteStore userBascketFavoriteStore = new clsUserBascketFavoriteStore
                {
                    ID = UserBascketId,
                    UserInfoId = UserId,
                    Code = lngCode.ToString("000000"),
                    Type = 1,
                    Confirm = false
                };
                _context.UserBascketFavoriteStores.Add(userBascketFavoriteStore);
                string[] strPSIds = Request.PMSIds.Split(',');
                List<Guid> lstPSIds = new List<Guid>();
                foreach (var item in strPSIds)
                {
                    if (item != "")
                    {
                        lstPSIds.Add(Guid.Parse(item));
                    }
                }

                List<clsProductModelStock> StockProductModel =
                    _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties).Where(x => x.ProductDate == DateTime.Parse(Request.ProductDate) &&
                        x.ExpireDate == DateTime.Parse(Request.ExpireDate) && x.ProductModelId == ProductModelId).ToList();

                List<clsProductModelStock> newStockProductModel = new List<clsProductModelStock>();
                foreach (var item in StockProductModel)
                {
                    if (CheckList(lstPSIds, item.ProductModelStockPropertySubProperties.Select(xx => xx.PropertySubPropertyId).ToList()))
                    {
                        newStockProductModel.Add(item);
                    }
                }
                //&& CheckList(lstPSIds, x.ProductModelStockPropertySubProperties.Select(xx => xx.PropertySubPropertyId).ToList()))
                //.AsEnumerable().FirstOrDefault();



                clsBascketFavoriteStoreProductModels bascketFavoriteStoreProductModels =
                    new clsBascketFavoriteStoreProductModels
                    {
                        UserBascketFavoriteStoreId = UserBascketId,
                        ProductModelStockId = newStockProductModel.FirstOrDefault().ID,
                        Count = lngCount
                    };
                _context.BascketFavoriteStoreProductModelses.Add(bascketFavoriteStoreProductModels);
            }
            else
            {
                UserBascketId = CurrentUserBascket.ID;

                string[] strPSIds = Request.PMSIds.Split(',');
                List<Guid> lstPSIds = new List<Guid>();
                foreach (var item in strPSIds)
                {
                    if (item != "")
                    {
                        lstPSIds.Add(Guid.Parse(item));
                    }
                }

                List<clsProductModelStock> StockProductModel =
                    _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties)
                        .Where(x => x.ProductDate == DateTime.Parse(Request.ProductDate) &&
                                    x.ExpireDate == DateTime.Parse(Request.ExpireDate) && x.ProductModelId == ProductModelId).ToList();

                List<clsProductModelStock> newStockProductModel = new List<clsProductModelStock>();
                foreach (var item in StockProductModel)
                {
                    if (CheckList(lstPSIds, item.ProductModelStockPropertySubProperties.Select(xx => xx.PropertySubPropertyId).ToList()))
                    {
                        newStockProductModel.Add(item);
                    }
                }

                //clsProductModelStock StockProductModel =
                //    _context.ProductModelStocks.Where(x => x.ProductDate == DateTime.Parse(Request.ProductDate) &&
                //     x.ExpireDate == DateTime.Parse(Request.ExpireDate) && x.ProductModelId == ProductModelId
                //     && CheckList(lstPSIds, x.ProductModelStockPropertySubProperties.Select(xx => xx.PropertySubPropertyId).ToList()))
                //    .AsEnumerable().FirstOrDefault();

                List<clsBascketFavoriteStoreProductModels> CurrentBascketFavoriteStoreProductModels = _context
                    .BascketFavoriteStoreProductModelses.Where(x => x.UserBascketFavoriteStoreId == UserBascketId).ToList();
                bool blnCheck = false;
                foreach (var item in CurrentBascketFavoriteStoreProductModels)
                {
                    if (item.ProductModelStockId == newStockProductModel.FirstOrDefault().ID)
                    {
                        item.Count += lngCount;
                        blnCheck = true;
                        break;
                    }
                }
                if (!blnCheck)
                {
                    clsBascketFavoriteStoreProductModels bascketFavoriteStoreProductModels =
                        new clsBascketFavoriteStoreProductModels
                        {
                            ProductModelStockId = newStockProductModel.FirstOrDefault().ID,
                            Count = lngCount,
                            UserBascketFavoriteStoreId = UserBascketId
                        };
                    _context.BascketFavoriteStoreProductModelses.Add(bascketFavoriteStoreProductModels);
                }
            }
            _context.SaveChanges();
        }
        return ViewComponent("ViewBasket");
    }

    [HttpPost]
    public IActionResult AddProductModelToBasketBulk([FromBody] List<RequestProductModelToBasketBulkDto> lstRequest)
    {
        bool IsUserLogined = User.Identity.IsAuthenticated;
        if (!IsUserLogined)
        {
        }
        else
        {
            Guid UserId = Guid.Parse(User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier)); //Guid.Parse("69DEF603-861A-4FDA-A470-6B5F9A2F4E7C");// User.Claims.FirstOrDefault();
            var CurrentUserBascket = _context.UserBascketFavoriteStores
                .FirstOrDefault(x => x.UserInfoId == UserId && x.Type == 1 && x.Confirm == false);

            List<string> lstError= new List<string>();
            foreach (var Request in lstRequest)
            {
                ProductModelUnitForPMAddToBasketDto ProductModel = _context.ProductModels.Include(x => x.ProductModelUnits)
                    .Where(x => x.AdditionalCode == Request.ProductModelAdditionalCode)
                    .Select(PM => new ProductModelUnitForPMAddToBasketDto
                    {
                        ProductModelId = PM.ID,
                        lstProductModelUnits = PM.ProductModelUnits.Where(x => x.IsActive == true)
                            .Select(Units => new UnitForPMAddToBasketDto
                            {
                                Count = Units.Count,
                                Level = Units.Level,
                                UnitId = Units.UnitId,
                                UnitName = Units.BaseInfo.Name
                            }).OrderBy(xx => xx.Level).ToList()
                    }).FirstOrDefault();
                //long lngCount = 0;
                //string[] strUnitCount = Request.UnitCount.Split(',');
                long lngCount = Request.Count;
                //foreach (var Unit in ProductModel.lstProductModelUnits)
                //{
                //    foreach (var item in strUnitCount)
                //    {
                //        if (item != "")
                //        {
                //            string[] str = item.Split('_');
                //            if (str[1] != "0")
                //            {
                //                if (str[0] == Unit.UnitName)
                //                {
                //                    lngCount += long.Parse(str[1]) * CalculateUnitCount(ProductModel.lstProductModelUnits, Unit.Level);
                //                }
                //            }
                //        }
                //    }
                //}

                Guid ProductModelId = ProductModel.ProductModelId;
                Guid UserBascketId = new Guid();
                if (CurrentUserBascket == null)
                {
                    long lngCode = 0;
                    var UserBasket = _context.UserBascketFavoriteStores.Where(x => x.Type == 1).OrderByDescending(x => x.Code).FirstOrDefault();
                    if (UserBasket != null)
                    {
                        lngCode = long.Parse(UserBasket.Code) + 1;
                    }
                    else
                        lngCode = 1;
                    UserBascketId = Guid.NewGuid();

                    clsUserBascketFavoriteStore userBascketFavoriteStore = new clsUserBascketFavoriteStore
                    {
                        ID = UserBascketId,
                        UserInfoId = UserId,
                        Code = lngCode.ToString("000000"),
                        Type = 1,
                        Confirm = false
                    };
                    _context.UserBascketFavoriteStores.Add(userBascketFavoriteStore);
                    CurrentUserBascket = userBascketFavoriteStore;

                    string[] strPSIds = Request.PMSIds.Split(',');
                    List<Guid> lstPSIds = new List<Guid>();
                    foreach (var item in strPSIds)
                    {
                        if (item != "")
                        {
                            lstPSIds.Add(Guid.Parse(item));
                        }
                    }

                    List<clsProductModelStock> StockProductModel =
                        _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties).Where(x => x.ProductDate == DateTime.Parse(Request.ProductDate) &&
                            x.ExpireDate == DateTime.Parse(Request.ExpireDate) && x.ProductModelId == ProductModelId).ToList();

                    List<clsProductModelStock> newStockProductModel = new List<clsProductModelStock>();
                    foreach (var item in StockProductModel)
                    {
                        if (CheckList(lstPSIds, item.ProductModelStockPropertySubProperties.Select(xx => xx.PropertySubPropertyId).ToList()))
                        {
                            newStockProductModel.Add(item);
                        }
                    }

                    clsBascketFavoriteStoreProductModels bascketFavoriteStoreProductModels =
                        new clsBascketFavoriteStoreProductModels
                        {
                            UserBascketFavoriteStoreId = UserBascketId,
                            ProductModelStockId = newStockProductModel.FirstOrDefault().ID,
                            Count = lngCount
                        };
                    _context.BascketFavoriteStoreProductModelses.Add(bascketFavoriteStoreProductModels);
                }
                else
                {
                    UserBascketId = CurrentUserBascket.ID;

                    string[] strPSIds = Request.PMSIds.Split(',');
                    List<Guid> lstPSIds = new List<Guid>();
                    foreach (var item in strPSIds)
                    {
                        if (item != "")
                        {
                            lstPSIds.Add(Guid.Parse(item));
                        }
                    }

                    List<clsProductModelStock> StockProductModel =
                        _context.ProductModelStocks.Include(x=>x.ProductModel).ThenInclude(x=>x.Product).Include(x => x.ProductModelStockPropertySubProperties)
                            .Where(x => x.ProductDate == DateTime.Parse(Request.ProductDate) &&
                                        x.ExpireDate == DateTime.Parse(Request.ExpireDate) && x.ProductModelId == ProductModelId).ToList();

                    List<clsProductModelStock> newStockProductModel = new List<clsProductModelStock>();
                    foreach (var item in StockProductModel)
                    {
                        if (CheckList(lstPSIds, item.ProductModelStockPropertySubProperties.Select(xx => xx.PropertySubPropertyId).ToList()))
                        {
                            newStockProductModel.Add(item);
                        }
                    }

                    List<clsBascketFavoriteStoreProductModels> CurrentBascketFavoriteStoreProductModels = _context
                        .BascketFavoriteStoreProductModelses.Where(x => x.UserBascketFavoriteStoreId == UserBascketId).ToList();
                    bool blnCheck = false;
                    foreach (var item in CurrentBascketFavoriteStoreProductModels)
                    {
                        if (newStockProductModel.Count != 0)
                        {
                            foreach (var PMS in newStockProductModel)
                            {

                                if (item.ProductModelStockId == PMS.ID)
                                {
                                    if (lngCount>PMS.StockCount)
                                    {
                                        string strPMName = PMS.ProductModel.Product.Name + " - " + PMS.ProductModel.Name;
                                        lstError.Add(strPMName);
                                        break;
                                    }
                                    item.Count += lngCount;
                                    blnCheck = true;
                                    break;
                                }
                            }

                        }
                    }
                    if (lstError.Count == 0)
                    {
                        if (!blnCheck)
                        {
                            if (newStockProductModel.Count != 0)
                            {
                                clsBascketFavoriteStoreProductModels bascketFavoriteStoreProductModels =
                                    new clsBascketFavoriteStoreProductModels
                                    {
                                        ProductModelStockId = newStockProductModel.FirstOrDefault().ID,
                                        Count = lngCount,
                                        UserBascketFavoriteStoreId = UserBascketId
                                    };
                                _context.BascketFavoriteStoreProductModelses.Add(bascketFavoriteStoreProductModels);
                            }
                        }
                    }
                }
            }
            if (lstError.Count!=0)
            {
                return BadRequest(lstError);
            }
            _context.SaveChanges();
        }
        return ViewComponent("ViewBasket");
    }

    private bool CheckList(List<Guid> lstFirst, List<Guid> lstSecond)
    {
        if (lstFirst.Count != lstSecond.Count) return false;
        List<bool> lstBln = new List<bool>();
        foreach (var item in lstFirst)
        {
            bool blnCheck = false;
            foreach (var item1 in lstSecond)
            {
                if (item == item1)
                {
                    blnCheck = true;
                    break;
                }
            }
            lstBln.Add(blnCheck);
        }
        foreach (var item in lstBln)
        {
            if (!item) return false;
        }
        return true;
    }

    [HttpPost]
    public IActionResult UpdateAllCart([FromBody] UpdateAllCartDto Request)
    {
        bool IsUserLogined = true;// User.Identity.IsAuthenticated;
        if (!IsUserLogined)
        {
        }
        else
        {
            Guid UserId = Guid.Parse(User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier));// Guid.Parse("69DEF603-861A-4FDA-A470-6B5F9A2F4E7C");// User.Claims.FirstOrDefault();
            clsUserBascketFavoriteStore BascketFavoriteStoreProductModels =
                _context.UserBascketFavoriteStores.Include(x => x.BascketFavoriteStoreProductModels)
                    .Where(x => x.UserInfoId == UserId && x.Confirm == false).FirstOrDefault();

            string[] strAllCart = Request.lstAllCart.Split(',');
            List<Guid> lstPMSIds = new List<Guid>();
            foreach (var item in strAllCart)
            {
                if (item != "")
                {
                    string[] ProductModelStockAndCount = item.Split('_');
                    Guid ProductModelStockId = Guid.Parse(ProductModelStockAndCount[0]);
                    lstPMSIds.Add(ProductModelStockId);
                }
            }

            List<clsProductModelStock> lstProductModelStocks = _context.ProductModelStocks.Include(x => x.ProductModel).ThenInclude(x => x.Product).Where(x => lstPMSIds.Contains(x.ID)).ToList();

            List<string> lstError = new List<string>();
            foreach (var item in strAllCart)
            {
                if (item != "")
                {
                    string[] ProductModelStockAndCount = item.Split('_');
                    Guid ProductModelStockId = Guid.Parse(ProductModelStockAndCount[0]);
                    //ProductModelUnitForPMAddToBasketDto ProductModel = _context.ProductModelStocks
                    //    .Where(x => x.ID == ProductModelStockId)
                    //    .Select(PMS => new ProductModelUnitForPMAddToBasketDto
                    //    {
                    //        ProductModelId = PMS.ProductModel.ID,
                    //        lstProductModelUnits = PMS.ProductModel.ProductModelUnits.Where(x => x.IsActive == true)
                    //            .Select(Units => new UnitForPMAddToBasketDto
                    //            {
                    //                Count = Units.Count,
                    //                Level = Units.Level,
                    //                UnitId = Units.UnitId,
                    //                UnitName = Units.BaseInfo.Name
                    //            }).OrderBy(xx => xx.Level).ToList()
                    //    }).FirstOrDefault();

                    if (BascketFavoriteStoreProductModels != null)
                    {
                        foreach (var item1 in BascketFavoriteStoreProductModels.BascketFavoriteStoreProductModels)
                        {
                            if (item1.ProductModelStockId == ProductModelStockId)
                            {
                                long lngCurrentPMSCount = long.Parse(ProductModelStockAndCount[1]);
                                clsProductModelStock PMS = lstProductModelStocks.Single(x => x.ID == ProductModelStockId);
                                long lngStockCount = PMS.StockCount;
                                if (lngCurrentPMSCount > lngStockCount)
                                {
                                    string strPMName = PMS.ProductModel.Product.Name + " - " + PMS.ProductModel.Name;
                                    lstError.Add(strPMName);
                                }
                                item1.Count = lngCurrentPMSCount;
                                break;
                            }
                        }
                    }
                }
            }
            if (lstError.Count != 0)
            {
                return BadRequest(lstError);
            }
            _context.SaveChanges();
        }

        ViewCartDto viewCart = new ViewCartDto
        {
            LangName = Request.LangName
        };

        return ViewComponent("ViewCart", viewCart);
    }

    [HttpPost]
    public IActionResult UpdateCart([FromBody] UpdateCartDto Request)
    {
        //var ProductModel = _context.ProductModels
        //    .Where(x => x.AdditionalCode == Request.AdditionalCode).Select(x => new
        //    {
        //        ProductModelId = x.ID
        //    }).FirstOrDefault();

        bool IsUserLogined = true;// User.Identity.IsAuthenticated;
        //long Count = 0;
        if (!IsUserLogined)
        {
            //if (Request.Type==3)
            //{
            //    CookieOptions option = new CookieOptions();
            //    option.Expires = DateTime.Now.AddDays(15);
            //    Response.Cookies.Append("ProductBascket", "", option);
            //    return ViewComponent("ViewCart");
            //}
            //var CurrentCookie = _httpContextAccessor.HttpContext.Request.Cookies["ProductBascket"];
            //var strCurrentCookie = "";
            //if (CurrentCookie != null)
            //{
            //    string[] CookieSplit = CurrentCookie.Split(',');
            //    for (int i = 0; i <= CookieSplit.Length - 1; i++)
            //    {
            //        if (CookieSplit[i] != "")
            //        {
            //            string[] ItemSplit = CookieSplit[i].Split('_');
            //            if (ItemSplit[0].Trim() == Request.AdditionalCode.Trim())
            //            {
            //                if (Request.Type == 1)
            //                    Count += long.Parse(ItemSplit[1].Trim().ToString());
            //                else if (Request.Type == 2)
            //                {
            //                   if((Count - long.Parse(ItemSplit[1].Trim().ToString()))>0)
            //                    {
            //                        Count -= long.Parse(ItemSplit[1].Trim().ToString());
            //                    }
            //                }
            //                strCurrentCookie += ItemSplit[0] + "_" + Count + ",";
            //            }
            //            else
            //            {
            //                strCurrentCookie += CookieSplit[i];
            //            }
            //        }
            //    }
            //    CookieOptions option = new CookieOptions();
            //    option.Expires = DateTime.Now.AddDays(15);
            //    Response.Cookies.Append("ProductBascket", strCurrentCookie + ",", option);
            //}
        }
        else
        {
            Guid UserId = Guid.Parse(User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier));// Guid.Parse("69DEF603-861A-4FDA-A470-6B5F9A2F4E7C");// User.Claims.FirstOrDefault();
            clsUserBascketFavoriteStore BascketFavoriteStoreProductModels =
                _context.UserBascketFavoriteStores.Include(x => x.BascketFavoriteStoreProductModels)
                    .Where(x => x.UserInfoId == UserId && x.Confirm == false).FirstOrDefault();
            //.Select(x => new UserBascketFavoriteStoresForBasketCountDto
            //{
            //    Code = x.Code,
            //    lstPM = x.BascketFavoriteStoreProductModels.Select(PM => new BascketFavoriteStoreProductModelsForBasketCountDto
            //    {
            //        Count = PM.Count,
            //        AdditionalCode=PM.ProductModel.AdditionalCode
            //    }).ToList(),
            //})

            if (Request.Type == 3)
            {
                BascketFavoriteStoreProductModels.IsDeleted = true;
                BascketFavoriteStoreProductModels.RemoveDateTime = DateTime.Now;
                _context.SaveChanges();

                ViewCartDto viewCart = new ViewCartDto
                {
                    LangName = Request.LangName
                };
                return ViewComponent("ViewCart", viewCart);
            }

            ProductModelUnitForPMAddToBasketDto ProductModel = _context.ProductModelStocks
                .Where(x => x.ID == Request.ProductModelStockID)
                .Select(PMS => new ProductModelUnitForPMAddToBasketDto
                {
                    ProductModelId = PMS.ProductModel.ID,
                    lstProductModelUnits = PMS.ProductModel.ProductModelUnits.Where(x => x.IsActive == true)
                        .Select(Units => new UnitForPMAddToBasketDto
                        {
                            Count = Units.Count,
                            Level = Units.Level,
                            UnitId = Units.UnitId,
                            UnitName = Units.BaseInfo.Name
                        }).OrderBy(xx => xx.Level).ToList()
                }).FirstOrDefault();
            long lngCount = 0;
            string[] strUnitCount = Request.UnitCount.Split(',');
            foreach (var Unit in ProductModel.lstProductModelUnits)
            {
                foreach (var item in strUnitCount)
                {
                    if (item != "")
                    {
                        string[] str = item.Split('_');
                        if (str[1] != "0")
                        {
                            if (str[0] == Unit.UnitName)
                            {
                                lngCount += long.Parse(str[1]) * CalculateUnitCount(ProductModel.lstProductModelUnits, Unit.Level);
                            }
                        }
                    }
                }
            }


            if (BascketFavoriteStoreProductModels != null)
            {
                foreach (var item in BascketFavoriteStoreProductModels.BascketFavoriteStoreProductModels)
                {
                    if (item.ProductModelStockId == Request.ProductModelStockID)
                    {
                        if (Request.Type == 1)
                        {
                            item.Count += lngCount;
                        }
                        else if (Request.Type == 2)
                        {
                            if ((item.Count - lngCount) > 0)
                            {
                                item.Count -= lngCount;
                            }
                        }
                        else if (Request.Type == 5)
                        {
                            item.Count = lngCount;
                        }
                        break;
                    }
                }
            }
            _context.SaveChanges();
        }

        ViewCartDto viewCart1 = new ViewCartDto
        {
            LangName = Request.LangName
        };
        return ViewComponent("ViewCart", viewCart1);
    }

    [HttpPost]
    public IActionResult DelItemCart([FromBody] DelItemCartDto Request)
    {
        bool IsUserLogined = true;// User.Identity.IsAuthenticated;
        if (!IsUserLogined)
        {
            //var CurrentCookie = _httpContextAccessor.HttpContext.Request.Cookies["ProductBascket"];
            //var strCurrentCookie = "";
            //if (CurrentCookie != null)
            //{
            //    string[] CookieSplit = CurrentCookie.Split(',');
            //    for (int i = 0; i <= CookieSplit.Length - 1; i++)
            //    {
            //        if (CookieSplit[i] != "")
            //        {
            //            string[] ItemSplit = CookieSplit[i].Split('_');
            //            if (ItemSplit[0].Trim() == Request.AdditionalCode.Trim())
            //            {
            //            }
            //            else
            //                strCurrentCookie += CookieSplit[i]+",";
            //        }
            //    }
            //    CookieOptions option = new CookieOptions();
            //    option.Expires = DateTime.Now.AddDays(15);
            //    Response.Cookies.Append("ProductBascket", strCurrentCookie + ",", option);
            //}
        }
        else
        {
            Guid UserId = Guid.Parse(User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier)); //Guid.Parse("69DEF603-861A-4FDA-A470-6B5F9A2F4E7C");// User.Claims.FirstOrDefault();
            clsUserBascketFavoriteStore BascketFavoriteStoreProductModels =
                _context.UserBascketFavoriteStores
                    .Include(x => x.BascketFavoriteStoreProductModels).ThenInclude(x => x.ProductModelStock.ProductModel).Where(x => x.UserInfoId == UserId)
                    .FirstOrDefault();
            if (BascketFavoriteStoreProductModels != null)
            {
                foreach (var item in BascketFavoriteStoreProductModels.BascketFavoriteStoreProductModels)
                {
                    if (item.ProductModelStockId == Request.ProductModelStockID)
                    {
                        item.IsDeleted = true;
                        item.RemoveDateTime = DateTime.Now;
                        break;
                    }
                }
            }
            _context.SaveChanges();
        }

        ViewCartDto viewCart1 = new ViewCartDto
        {
            LangName = ""
        };
        return ViewComponent("ViewCart", viewCart1);
    }

    [HttpPost]
    public ActionResult SaveOrder([FromBody] UserOrderFromStore userOrderFromStore)
    {
        if (User.Identity.IsAuthenticated)
        {
            List<string> lstAdditionalCode = new List<string>();
            Guid UserId = Guid.Parse(User.Identity.GetUserClaimValue(ClaimTypes.NameIdentifier));// Guid.Parse("69DEF603-861A-4FDA-A470-6B5F9A2F4E7C");// User.Claims.FirstOrDefault();
            UserBascketFavoriteStoresDto BascketFavoriteStoreProductModels =
                _context.UserBascketFavoriteStores.Include(x => x.BascketFavoriteStoreProductModels)
                    .Where(x => x.UserInfoId == UserId && x.Confirm == false)
                    .Select(x => new UserBascketFavoriteStoresDto
                    {
                        Id = x.ID,
                        Code = x.Code,
                        lstPM = x.BascketFavoriteStoreProductModels
                            .Select(PM => new ProductModelForStoreSaveOrderDto
                            {
                                ProductDate = PM.ProductModelStock.ProductDate,
                                ExpireDate = PM.ProductModelStock.ExpireDate,
                                ProductModelStockId = PM.ProductModelStockId,
                                ProductModelId = PM.ProductModelStock.ProductModelId,
                                lstPropertySubPropertyIdsForPMSFIds =
                                PM.ProductModelStock.ProductModelStockPropertySubProperties.Select(x => x.ID).ToList(),
                                Count = PM.Count
                            }).ToList(),
                    }).FirstOrDefault();

            if (BascketFavoriteStoreProductModels != null)
            {
                if (BascketFavoriteStoreProductModels.lstPM.Count != 0)
                {
                    StoreInsertNewSellFactorAndProductModelsFrm request =
                        new StoreInsertNewSellFactorAndProductModelsFrm
                        {
                            BasketFavoriteId = BascketFavoriteStoreProductModels.Id,
                            BuyerId = UserId,
                            AddressId = userOrderFromStore.AddressId,
                            AddressType = userOrderFromStore.AddressType,
                            lstPMFSSOrder = BascketFavoriteStoreProductModels.lstPM.Select(item => new RequestForProductModelForStoreSaveOrderDto
                            {
                                ProductModelStockId = item.ProductModelStockId,
                                Count = item.Count,
                            }).ToList()
                        };

                    request.UserId = UserId;
                    ResultDto<ResultStoreInsertNewSellFactorAndProductModelsDto> result =
                        _storeProductModelFacad.insertNewSellFactorAndProductModelsService.InsertNewSellFactorAndProductModels(request);

                    //return new JsonResult(result);
                    if (result.IsSuccess)
                    {
                        return new JsonResult(new { State = "Success" });
                    }
                    else
                        return new JsonResult(new { State = "error", Message = result.Message });
                }
            }
            return new JsonResult(new { State = "error", Message = "Your basket is empty" });
        }
        else
            return new JsonResult(new { State = "error", Message = "Please login to your account" });
    }

    [HttpPost]
    public IActionResult GetAllCart([FromBody] RequestGetAllCartDto Request)
    {
        ViewCartDto viewCart = new ViewCartDto
        {
            LangName = Request.LangName
        };
        return ViewComponent("ViewCart", viewCart);
    }

    public IActionResult GetBasketCount()
    {
        return ViewComponent("ViewBasket");
    }

    public IActionResult FirstPage()
    {
        return View();
    }

    public async Task<IActionResult> UserProfile()
    {
        //var x = await _storeUserFacad.RegisterUserServices.RegisterUserTest("09120280634");
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
public class UserOrderFromStore
{
    public Guid AddressId { get; set; }
    public string AddressType { get; set; }
}

public class RequestGetAllCountryProvinceCityAreaRouteDto
{
    public string LangName { get; set; }
}
public class RequestGetAllCartDto
{
    public string LangName { get; set; }
}
public class RequestGetBasketCountDto
{
    public string LangName { get; set; }
}

public class RequestProductModelToBasketBulkDto
{
    public string ProductModelAdditionalCode { get; set; }
    public long Count { get; set; }
    public string ProductDate { get; set; }
    public string ExpireDate { get; set; }
    public string PMSIds { get; set; }
}

public class RequestProductModelToCookieDto
{
    public string ProductModelAdditionalCode { get; set; }
    public string UnitCount { get; set; }
    public string ProductDate { get; set; }
    public string ExpireDate { get; set; }
    public string PMSIds { get; set; }
}

public class DelItemCartDto
{
    //public string AdditionalCode { get; set; }
    public Guid ProductModelStockID { get; set; }
}

public class UpdateCartDto
{
    //public string AdditionalCode { get; set; }
    /// <summary>
    /// 1-increase
    /// 2-decrease
    /// 3-deleteAll
    /// 4-delete
    /// 5-Update
    /// </summary>
    /// 
    public int Type { get; set; }
    public Guid ProductModelStockID { get; set; }
    public string UnitCount { get; set; }
    public string LangName { get; set; }
    //public long Count { get; set; }
}

public class UpdateAllCartDto
{
    public string LangName { get; set; }
    public string lstAllCart { get; set; }
}