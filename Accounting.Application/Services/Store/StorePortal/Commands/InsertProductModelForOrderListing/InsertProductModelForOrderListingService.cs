using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.StorePortal.Commands.InsertProductModelForOrderListing;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Store.BascketFavorite;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Store.StorePortal.Commands.InsertProductModelForOrderListing;

public partial class InsertProductModelForOrderListingService : IInsertProductModelForOrderListingService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;

    public InsertProductModelForOrderListingService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }

    public ResultDto InsertUpdateProductModelForOrderListing(List<RequestProductModelForOrderListingDto> lstRequest)
    {
        Guid UserId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var CurrentUserBascket = _context.UserBascketFavoriteStores
            .FirstOrDefault(x => x.UserInfoId == UserId && x.Type == 1 && x.Confirm == false);
        DateTime _now = _dateTimeService.GetDateTimeNow();

        //foreach (var Request in lstRequest)
        //{
        //ProductModelUnitForPMAddToBasketDto ProductModel = _context.ProductModels.Include(x => x.ProductModelUnits)
        //    .Where(x => x.AdditionalCode == Request.ProductModelAdditionalCode)
        //    .Select(PM => new ProductModelUnitForPMAddToBasketDto
        //    {
        //        ProductModelId = PM.ID,
        //        lstProductModelUnits = PM.ProductModelUnits.Where(x => x.IsActive == true)
        //            .Select(Units => new UnitForPMAddToBasketDto
        //            {
        //                Count = Units.Count,
        //                Level = Units.Level,
        //                UnitId = Units.UnitId,
        //                UnitName = Units.BaseInfo.Name
        //            }).OrderBy(xx => xx.Level).ToList()
        //    }).FirstOrDefault();

        //long lngCount = Request.Count;

        //Guid ProductModelId = ProductModel.ProductModelId;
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

            //string[] strPSIds = Request.PMSIds.Split(',');
            //List<Guid> lstPSIds = new List<Guid>();
            //foreach (var item in strPSIds)
            //{
            //    if (item != "")
            //    {
            //        lstPSIds.Add(Guid.Parse(item));
            //    }
            //}

            //List<clsProductModelStock> StockProductModel =
            //    _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties).Where(x => x.ProductDate == DateTime.Parse(Request.ProductDate) &&
            //        x.ExpireDate == DateTime.Parse(Request.ExpireDate) && x.ProductModelId == ProductModelId).ToList();

            //List<clsProductModelStock> newStockProductModel = new List<clsProductModelStock>();
            //foreach (var item in lstRequest)
            //{
            //    if (CheckList(lstPSIds, item.ProductModelStockPropertySubProperties.Select(xx => xx.PropertySubPropertyId).ToList()))
            //    {
            //        newStockProductModel.Add(item);
            //    }
            //}

            foreach (var item in lstRequest)
            {
                clsBascketFavoriteStoreProductModels bascketFavoriteStoreProductModels =
                new clsBascketFavoriteStoreProductModels
                {
                    UserBascketFavoriteStoreId = UserBascketId,
                    ProductModelStockId = item.ProductModelStockId,//newStockProductModel.FirstOrDefault().ID,
                    Count = item.Count,
                    CreatorId = UserId,
                    InsertDateTime = _now
                };
                _context.BascketFavoriteStoreProductModelses.Add(bascketFavoriteStoreProductModels);
            }
        }
        else
        {
            UserBascketId = CurrentUserBascket.ID;

            //string[] strPSIds = Request.PMSIds.Split(',');
            //List<Guid> lstPSIds = new List<Guid>();
            //foreach (var item in strPSIds)
            //{
            //    if (item != "")
            //    {
            //        lstPSIds.Add(Guid.Parse(item));
            //    }
            //}

            //List<clsProductModelStock> StockProductModel =
            //    _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties)
            //        .Where(x => x.ProductDate == DateTime.Parse(Request.ProductDate) &&
            //                    x.ExpireDate == DateTime.Parse(Request.ExpireDate) && x.ProductModelId == ProductModelId).ToList();

            //List<clsProductModelStock> newStockProductModel = new List<clsProductModelStock>();
            //foreach (var item in StockProductModel)
            //{
            //    if (CheckList(lstPSIds, item.ProductModelStockPropertySubProperties.Select(xx => xx.PropertySubPropertyId).ToList()))
            //    {
            //        newStockProductModel.Add(item);
            //    }
            //}

            List<clsBascketFavoriteStoreProductModels> CurrentBascketFavoriteStoreProductModels = _context
                .BascketFavoriteStoreProductModelses.Where(x => x.UserBascketFavoriteStoreId == UserBascketId).ToList();
            bool blnCheck = false;
            foreach (var item in CurrentBascketFavoriteStoreProductModels)
            {
                foreach (var PM in lstRequest)
                {
                    if (item.ProductModelStockId == PM.ProductModelStockId)
                    {
                        item.Count = PM.Count;
                        item.UpdateDateTime = _now;
                        item.UpdaterId = UserId;
                        blnCheck = true;
                        break;
                    }
                }
            }
            if (!blnCheck)
            {
                foreach (var PM in lstRequest)
                {
                    clsBascketFavoriteStoreProductModels bascketFavoriteStoreProductModels =
                    new clsBascketFavoriteStoreProductModels
                    {
                        ProductModelStockId = PM.ProductModelStockId,
                        Count = PM.Count,
                        UserBascketFavoriteStoreId = UserBascketId
                    };
                    _context.BascketFavoriteStoreProductModelses.Add(bascketFavoriteStoreProductModels);
                }
            }
        }
        _context.SaveChanges();
        return new ResultDto
        {
            IsSuccess = true,
            Message = "insert was done correctly"
        };
    }
}