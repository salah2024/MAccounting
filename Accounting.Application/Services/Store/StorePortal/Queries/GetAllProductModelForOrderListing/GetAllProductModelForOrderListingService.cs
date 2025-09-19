using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.StorePortal.Queries.GetAllProductModelForOrderListing;
using Accounting.Application.Services.Store.Common;
using Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.StorePortal.Queries.GetAllProductModelForOrderListing;

public class GetAllProductModelForOrderListingService : IGetAllProductModelForOrderListingService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private List<BascketFavoriteStoreProductModelDto> lstProductModelInBasket = new List<BascketFavoriteStoreProductModelDto>();

    public GetAllProductModelForOrderListingService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;

        Guid UserId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        lstProductModelInBasket =
        _context.BascketFavoriteStoreProductModelses.Include(x => x.UserBascketFavoriteStore)
            .Where(x => x.UserBascketFavoriteStore.UserInfoId == UserId && x.UserBascketFavoriteStore.Confirm == false).Select(x => new BascketFavoriteStoreProductModelDto
            {
                ProductModelStockId = x.ProductModelStockId,
                Count = x.Count,
            }).ToList();
    }

    private long GetBasketCountWithPMSId(Guid ProductModelStockId)
    {
        foreach (var item in lstProductModelInBasket)
        {
            if (item.ProductModelStockId == ProductModelStockId)
            {
                return item.Count;
            }
        }
        return 0;
    }

    public ResultDto<List<ProductModelForStoreDto>> GetAllProductModelForOrderListing(RequestGetAllProductModelForOrderListingDto Request)
    {
        Guid LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        Guid currentUserId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        List<Guid> lstCustomerPlaceInfoIds = _context.CustomerPlaceInfo.Include(x => x.CustomerPlaceInfoGuilds).Where(x => x.UserInfoId == currentUserId).Select(x => x.ID).ToList();
        if (lstCustomerPlaceInfoIds.Count == 0)
        {
            string strMessage1 = "this user don't have a place";
            return new ResultDto<List<ProductModelForStoreDto>>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage1,
                ListCount = 0
            };
        }

        List<Guid> lstGuilds = _context.CustomerPlaceInfoGuilds.Where(x => lstCustomerPlaceInfoIds.Contains(x.CustomerPlaceInfoId)).Select(x => x.GuildId).ToList();

        var AllProductModelStock = _context.ProductModelStocks.Select(x => new ProductModelForStoreDto
        {
            Id = x.ID,
            CategoryId = x.ProductModel.Product.CategoryId,
            Categories = x.ProductModel.Product.ProductCategories.Select(cat => new CategoriesForOrderListingDto
            {
                CategoryId = cat.CategoryId,
                CategoryName = cat.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                cat.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : cat.Category.Name
            }).ToList(),
            lstGuilds = x.ProductModel.Product.ProductsGuilds.Select(x => x.GuildId).ToList(),
            AdditionalCode = x.ProductModel.AdditionalCode,
            CategoryName = x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.ProductModel.Product.Category.Name,
            ProductModelShowName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    x.ProductModel.Product.Name + " - " +
                    (x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModel.Name : ""),
            ProductModelMediaId = x.ProductModel.ProductModelMedias.Select(x => x.ID).FirstOrDefault(),
            ProductId = x.ProductModel.ProductId,
            ProductModelId = x.ProductModel.ID,
            ProductName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    x.ProductModel.Product.Name,
            ProductDescription = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                    x.ProductModel.Product.Description,
            ProductModelName = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    x.ProductModel.Name,
            BrandMediaId = x.ProductModel.Product.Brand.BrandMedias.Select(x => x.ID).FirstOrDefault(),
            BrandName = x.ProductModel.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.ProductModel.Product.Brand.Name,
            BrandId = x.ProductModel.Product.BrandId,
            ProductModelDescription = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                    x.ProductModel.Description,
            //FileName = x.ProductModel.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
            ProductDate = x.ProductDate,
            ExpireDate = x.ExpireDate,
            StorehouseId = x.StorehouseId,
            StockCount = x.StockCount,
            dStoreSellPrice = x.MainSellPrice,
            IsInBasket = lstProductModelInBasket.Select(PMIB => PMIB.ProductModelStockId).Contains(x.ID),
            FilePath = x.ProductModel.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
            lstProductModelUnitForStoreGetAllProductModels = x.ProductModel.ProductModelUnits
                    .Where(xx => xx.IsActive == true).OrderBy(xx => xx.Level)
                    .Select(PMU => new ProductModelUnitForStoreGetAllProductModelDto
                    {
                        Count = PMU.Count,
                        Level = PMU.Level,
                        LevelNumRelativeToLevel = PMU.LevelNumRelativeToLevel,
                        UnitId = PMU.UnitId,
                        UnitBaseName = PMU.BaseInfo.Name,
                        UnitName = PMU.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            PMU.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            PMU.BaseInfo.Name,
                    }).ToList(),
            lstPropertySubPropertyIds = x.ProductModel.ProductModelPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsDto
            {
                PropertyId = xx.PropertySubProperty.PropertyId,
                PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    xx.PropertySubProperty.Property.Name,
                SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    xx.PropertySubProperty.SubProperty.Name,
                InsertDateTime = xx.PropertySubProperty.InsertDateTime
            }).OrderBy(x => x.InsertDateTime).ToList(),
        }).OrderBy(x => x.AdditionalCode).AsQueryable();

        //var AllProductModel = _context.ProductModels
        //    .Select(x => new ProductModelForStoreDto
        //    {
        //        CategoryId = x.Product.CategoryId,
        //        Categories = x.Product.ProductCategories.Select(cat => new CategoriesForOrderListingDto
        //        {
        //            CategoryId = cat.CategoryId,
        //            CategoryName = cat.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //            cat.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : cat.Category.Name
        //        }).ToList(),
        //        //AllCategoryIds = x.Product.ProductCategories.Select(x => x.CategoryId).ToList(),
        //        lstGuilds = x.Product.ProductsGuilds.Select(x => x.GuildId).ToList(),
        //        AdditionalCode = x.AdditionalCode,
        //        CategoryName = x.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //            x.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Product.Category.Name,
        //        ProductModelShowName = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //            x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
        //            x.Product.Name + " - " +
        //            (x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //                x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
        //                x.Name.ToLower() != "withoutmodel" ? " " + x.Name : ""),
        //        ProductModelMediaId = x.ProductModelMedias.Select(x => x.ID).FirstOrDefault(),
        //        ProductId = x.ProductId,
        //        ProductModelId = x.ID,
        //        ProductName = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //            x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
        //            x.Product.Name,
        //        ProductDescription = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //            x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
        //            x.Product.Description,
        //        ProductModelName = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //            x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
        //            x.Name,
        //        //BrandFileName = x.Product.Brand.BrandMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
        //        //BrandFilePath = x.Product.Brand.BrandMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
        //        BrandMediaId = x.Product.Brand.BrandMedias.Select(x => x.ID).FirstOrDefault(),
        //        BrandName = x.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //            x.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Product.Brand.Name,
        //        BrandId = x.Product.BrandId,
        //        ProductModelDescription = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //            x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
        //            x.Description,
        //        FileName = x.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
        //        FilePath = x.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
        //        //MediaTypeName = x.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.MediaType.Name,
        //        //lstTranslateShowName = x.Product.ProductTranslates.Select(Pro => new ProductModelTranslateForStoreDto
        //        //{
        //        //    ProductTranslate = Pro.Name,
        //        //    ProductModelTranslate
        //        //        = x.ProductModelTranslates.Where(xx => xx.LanguageId == Pro.LanguageId).FirstOrDefault() != null ?
        //        //            x.ProductModelTranslates.Where(xx => xx.LanguageId == Pro.LanguageId).FirstOrDefault().Name : null
        //        //}).ToList(),
        //        lstProductModelUnitForStoreGetAllProductModels = x.ProductModelUnits
        //            .Where(xx => xx.IsActive == true).OrderBy(xx => xx.Level)
        //            .Select(PMU => new ProductModelUnitForStoreGetAllProductModelDto
        //            {
        //                Count = PMU.Count,
        //                Level = PMU.Level,
        //                LevelNumRelativeToLevel = PMU.LevelNumRelativeToLevel,
        //                UnitId = PMU.UnitId,
        //                UnitBaseName = PMU.BaseInfo.Name,
        //                UnitName = PMU.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //                    PMU.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
        //                    PMU.BaseInfo.Name,
        //            }).ToList(),
        //        lstPropertySubPropertyIds = x.ProductModelPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsDto
        //        {
        //            PropertyId = xx.PropertySubProperty.PropertyId,
        //            PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //                xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
        //                xx.PropertySubProperty.Property.Name,
        //            SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //                xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
        //                xx.PropertySubProperty.SubProperty.Name,
        //            InsertDateTime = xx.PropertySubProperty.InsertDateTime
        //        }).OrderBy(x => x.InsertDateTime).ToList(),
        //        lstProductModelStockForStore = x.ProductModelStocks.Where(x => x.StockCount > 0)
        //            .Select(PMS => new ProductModelStockForStoreDto
        //            {
        //                ProductModelStockId = PMS.ID,
        //                ProductModelId = PMS.ProductModelId,
        //                ProductDate = PMS.ProductDate,
        //                ExpireDate = PMS.ExpireDate,
        //                StorehouseId = PMS.StorehouseId,
        //                StockCount = PMS.StockCount,
        //                IsInBasket = lstProductModelInBasket.Select(PMIB => PMIB.ProductModelStockId).Contains(PMS.ID),
        //                dStoreSellPrice = PMS.MainSellPrice,
        //                lstPMPSOnlyIds = PMS.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
        //                lstPropertySubPropertyIds =
        //                    PMS.ProductModelStockPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsDto
        //                    {
        //                        PropertyId = xx.PropertySubProperty.PropertyId,
        //                        PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //                            xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
        //                            xx.PropertySubProperty.Property.Name,
        //                        SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
        //                            xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
        //                            xx.PropertySubProperty.SubProperty.Name,
        //                        InsertDateTime = xx.PropertySubProperty.InsertDateTime
        //                    }).OrderBy(x => x.InsertDateTime).ToList(),
        //            }).ToList(),
        //    }).OrderBy(x => x.AdditionalCode).AsQueryable();

        ////موقتا برای تست محمد صنفها غیر فعال گردیده است بعدا بایستی باز گردد

        //for (int i = 0; i < lstGuilds.Count; i++)
        //{
        //if (lstGuilds.Count != 0)
        //AllProductModel = AllProductModel.Where(x => x.lstGuilds.Contains(lstGuilds.FirstOrDefault()));// || x.lstGuilds.Contains(lstGuilds.LastOrDefault());

        //}
        if (Request.CategoryId != null)
        {
            //List<Guid?> lstCategoryIds = new List<Guid?>();
            //string[] lstCatString = Request.CategoryId.Split(',');
            //lstCategoryIds = GetCategories(lstCatString, lstCategoryIds);
            AllProductModelStock = AllProductModelStock.Where(x => x.Categories.Select(x => x.CategoryId).Contains(Request.CategoryId) || x.CategoryId == Request.CategoryId);
        }
        else if (Request.BrandId != null && Request.BrandId != "")
        {
            Guid gBrandId = Guid.Parse(Request.BrandId);
            AllProductModelStock = AllProductModelStock.Where(x => x.BrandId == gBrandId);
        }
        //else if (Request.ProductId != null)
        //{
        //    AllProductModelStock = AllProductModelStock.Where(x => x.ProductId == Request.ProductId);
        //}

        if (Request.OnlyAvailable)
        {
            AllProductModelStock = AllProductModelStock.Where(x => x.StockCount != 0);
        }
        if (Request.MinPrice != null && Request.MaxPrice != null)
        {
            AllProductModelStock = AllProductModelStock
                .Where(x => x.dStoreSellPrice > Request.MinPrice
                            && x.dStoreSellPrice < Request.MaxPrice);
        }
        else if (Request.MinPrice != null && Request.MaxPrice == null)
        {
            AllProductModelStock = AllProductModelStock
                .Where(x => x.dStoreSellPrice > Request.MinPrice);
        }
        else if (Request.MaxPrice != null && Request.MinPrice == null)
        {
            AllProductModelStock = AllProductModelStock
                .Where(x => x.dStoreSellPrice < Request.MaxPrice);
        }
        if (Request.Filter != null)
        {
            AllProductModelStock = AllProductModelStock.Where(x => x.ProductModelName.Contains(Request.Filter)
                                                         || x.ProductModelDescription.Contains(Request.Filter)
                                                         || x.ProductName.Contains(Request.Filter)
                                                         || x.ProductDescription.Contains(Request.Filter));
        }
        int rowsCount = 0;
        List<ProductModelForStoreDto> lstPMS =
            AllProductModelStock.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();

        //List<clsCategory> lstCategory = _context.Categories
        //    .Where(Cat => Cat.Children.Any(m => Cat.ID == m.ParentId)).ToList();

        if (lstPMS != null)
        {
            List<Guid> lstProductModelId = new List<Guid>();
            foreach (var item in lstPMS)
            {
                lstProductModelId.Add(item.ProductModelId);
            }
            List<OffProductModelStockForStoreDto> lstOffs = _context.ProductModelOffInDates.Where(x => lstProductModelId.Contains(x.ProductModelId) && x.FromDate <= DateTime.Now && x.ToDate > DateTime.Now && (x.UseFor.Name.ToLower() == "store" || x.UseFor.Name.ToLower() == "allsystem"))
                .Select(xx => new OffProductModelStockForStoreDto
                {
                    ProductModelId = xx.ProductModelId,
                    UnitBaseName = xx.Unit.Name,
                    UnitName = xx.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        xx.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        xx.Unit.Name,//عنوان واحد فروش رفته 
                    lstOffs = xx.ProductModelOffInDateDetailsOffs == null ? null :
                        xx.ProductModelOffInDateDetailsOffs
                            .Select(OffsForGetAllPM => new OffsForStoreGetAllProductModelDto
                            {
                                OffValue = OffsForGetAllPM.OffValue,
                                OffTypeName = OffsForGetAllPM.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                    OffsForGetAllPM.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                    OffsForGetAllPM.OffType.Name,
                                Value = OffsForGetAllPM.Value
                            }).OrderBy(x => x.Value).ToList(),
                    lstGifts = xx.ProductModelOffInDateDetailsGifts == null ? null :
                        xx.ProductModelOffInDateDetailsGifts
                            .Select(GiftsForGetAllPM => new GiftsForStoreGetAllProductModelDto
                            {
                                Value = GiftsForGetAllPM.Value,//مقدار واحد خریداری شده
                                                               //لیستی از جوایز برای به ازای هر واحد خریداری شده
                                                               //lstGiftValues = GiftsForGetAllPM.ProductModelOffInDateDetailsGiftValues == null ? null :
                                                               //    GiftsForGetAllPM.ProductModelOffInDateDetailsGiftValues
                                                               //   .Select(GiftValues => new GiftValuesForStoreGetAllProductModelDto
                                                               //   {
                                                               //       //عنوان محصول جایزه داده شده
                                                               //       //ProductModelName = GiftValues.ProductModel.Name,
                                                               //       //واحد
                                                               //       //UnitName = GiftValues.Unit.Name,
                                                               //       //مقدار محصول جایزه داده شده
                                                               //       //Value = GiftValues.Value
                                                               //   }).ToList(),
                            }).OrderBy(x => x.Value).ToList()
                }).ToList();

            foreach (var item in lstPMS)
            {
                item.Off = lstOffs.Where(x => x.ProductModelId == item.ProductModelId).FirstOrDefault();
                item.lstPropertySubPropertyNames = item.lstPropertySubPropertyIds.Count != 0
                    ? clsStoreCommon.GetPropertySubPropertyNames(item.lstPropertySubPropertyIds)
                    : new List<GetAllProductModelPropertySubPropertyStringDto>();
                //if (item.lstProductModelStockForStore != null)
                //{
                //    foreach (var item1 in item.lstProductModelStockForStore)
                //    {
                //        item1.lstPropertySubPropertyNames = item1.lstPropertySubPropertyIds.Count != 0
                //            ? clsStoreCommon.GetPropertySubPropertyNames(item1.lstPropertySubPropertyIds)
                //            : new List<GetAllProductModelPropertySubPropertyStringDto>();
                //    }
                //}

                item.CountInBasket = GetBasketCountWithPMSId(item.Id);

                //List<string> lst = new List<string>();
                //lst = GetCategoriesName(lstCategory, item.CategoryId, lst);
                //string strName = "";
                //if (lst.Count > 1)
                //{
                //    for (int i = lst.Count - 1; i >= 0; i--)
                //    {
                //        if ((i - 1) < 0)
                //            strName += lst[i];
                //        else
                //            strName += lst[i] + " / ";
                //    }
                //}
                //item.CategoryName = strName;
            }
        }

        string strMessage = "the list was return correctly";
        return new ResultDto<List<ProductModelForStoreDto>>()
        {
            Data = lstPMS,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}

public class BascketFavoriteStoreProductModelDto
{
    public Guid ProductModelStockId { get; set; }
    public long Count { get; set; }
}
