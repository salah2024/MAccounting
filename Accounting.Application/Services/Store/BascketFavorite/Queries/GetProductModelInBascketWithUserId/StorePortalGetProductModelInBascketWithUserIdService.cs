using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;

public class StorePortalGetProductModelInBascketWithUserIdService : IStorePortalGetProductModelInBascketWithUserIdService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public StorePortalGetProductModelInBascketWithUserIdService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private List<ProductModelInBasketPropertySubPropertyStringDto>
        GetPropertySubPropertyNames(List<ProductModelInBasketPropertySubPropertyIdsDto> lstPSIds)
    {
        List<ProductModelInBasketPropertySubPropertyDto> lstPMPS =
            new List<ProductModelInBasketPropertySubPropertyDto>();
        foreach (var item in lstPSIds)
        {
            ProductModelInBasketPropertySubPropertyDto PS
                = new ProductModelInBasketPropertySubPropertyDto();

            if (!lstPMPS.Any(x => x.PropertyId == item.PropertyId))
            {
                List<string> str = new List<string>();
                str.Add(item.SubPropertyName);
                PS.PropertyId = item.PropertyId;
                PS.PropertyName = item.PropertyName;
                PS.lstSubPropertyName = str;
                lstPMPS.Add(PS);
            }
            else
            {
                PS = lstPMPS.Where(x => x.PropertyId == item.PropertyId).FirstOrDefault();
                PS.lstSubPropertyName.Add(item.SubPropertyName);
            }
        }

        List<ProductModelInBasketPropertySubPropertyStringDto> lstPMPSString =
            new List<ProductModelInBasketPropertySubPropertyStringDto>();
        foreach (var P in lstPMPS)
        {
            string SubPropertys = "";
            for (int i = 0; i <= P.lstSubPropertyName.Count - 1; i++)
            {
                if ((i + 1) != P.lstSubPropertyName.Count)
                {
                    SubPropertys += P.lstSubPropertyName[i] + " , ";
                }
                else
                    SubPropertys += P.lstSubPropertyName[i];
            }
            ProductModelInBasketPropertySubPropertyStringDto PSString =
                new ProductModelInBasketPropertySubPropertyStringDto();
            PSString.PropertyName = P.PropertyName;
            PSString.SubPropertyNames = SubPropertys;
            lstPMPSString.Add(PSString);
        }
        return lstPMPSString;
    }

    public ResultDto<UserBasketForStoreWithUserIdDto>
        StorePortalGetProductModelInBascketWithUserId()
    {
        Guid LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        Guid UserId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        UserBasketForStoreWithUserIdDto BascketFavoriteStoreProductModels =
            _context.UserBascketFavoriteStores.Include(x => x.BascketFavoriteStoreProductModels)
                .Where(x => x.UserInfoId == UserId && x.Confirm == false)
                .Select(x => new UserBasketForStoreWithUserIdDto
                {
                    Code = x.Code,
                    lstPM = x.BascketFavoriteStoreProductModels.Select(PM => new ProductModelForStoreWithUserIdDto
                    {
                        ProductName = PM.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            PM.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            PM.ProductModelStock.ProductModel.Product.Name,
                        ProductModelName = PM.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            PM.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            PM.ProductModelStock.ProductModel.Name,
                        ProductDescription = PM.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            PM.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                            PM.ProductModelStock.ProductModel.Product.Description,
                        ProductModelDescription = PM.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            PM.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                            PM.ProductModelStock.ProductModel.Description,
                        BrandName = PM.ProductModelStock.ProductModel.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            PM.ProductModelStock.ProductModel.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            PM.ProductModelStock.ProductModel.Product.Brand.Name,
                        ProductModelShowName = PM.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        PM.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        PM.ProductModelStock.ProductModel.Product.Name + " - " +
                        (PM.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        PM.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        PM.ProductModelStock.ProductModel.Name.ToLower() != "withoutmodel" ? " " + PM.ProductModelStock.ProductModel.Name : ""),
                        CategoryName = PM.ProductModelStock.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            PM.ProductModelStock.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : PM.ProductModelStock.ProductModel.Product.Category.Name,
                        Categories = PM.ProductModelStock.ProductModel.Product.ProductCategories.Select(cat => new CategoriesForBascketWithUserIdDto
                        {
                            CategoryId = cat.CategoryId,
                            CategoryName = cat.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            cat.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : cat.Category.Name
                        }).ToList(),
                        BrandMediaId = PM.ProductModelStock.ProductModel.Product.Brand.BrandMedias.Select(x => x.ID).FirstOrDefault(),
                        //FileName = PM.ProductModelStock.ProductModel.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
                        //FilePath = PM.ProductModelStock.ProductModel.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
                        //MediaTypeName = PM.ProductModelStock.ProductModel.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.MediaType.Name,
                        ProductModelMediaId = PM.ProductModelStock.ProductModel.ProductModelMedias.Select(x => x.ID).FirstOrDefault(),
                        ProductModelStockId = PM.ProductModelStockId,
                        ProductDate = PM.ProductModelStock.ProductDate,
                        ExpireDate = PM.ProductModelStock.ExpireDate,
                        AdditionalCode = PM.ProductModelStock.ProductModel.AdditionalCode,
                        Count = PM.Count,
                        StockCount = PM.ProductModelStock.StockCount,
                        //StoreSellPrice = string.Format("{0:#,###0.#}", (long)PM.ProductModelStock.ProductModelStockStoreSellPriceHistories.Where(x => x.IsActive == true).FirstOrDefault().StoreSellPrice),
                        dStoreSellPrice = PM.ProductModelStock.MainSellPrice,//PM.ProductModelStock.ProductModelStockStoreSellPriceHistories.Where(x => x.IsActive == true).FirstOrDefault().StoreSellPrice,
                        ProductModelId = PM.ProductModelStock.ProductModelId,
                        lstProductModelUnitForStoreProductDetails = PM.ProductModelStock.ProductModel.ProductModelUnits
                            .Where(xx => xx.IsActive == true).OrderBy(xx => xx.Level)
                            .Select(PMU => new ProductModelUnitForPMInBascketWithUserId
                            {
                                Id = PMU.ID,
                                IsActive = PMU.IsActive,
                                Count = PMU.Count,
                                Level = PMU.Level,
                                LevelNumRelativeToLevel = PMU.LevelNumRelativeToLevel,
                                UnitId = PMU.UnitId,
                                UnitName = PMU.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                    PMU.BaseInfo.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                    PMU.BaseInfo.Name,
                                UnitBaseName = PMU.BaseInfo.Name
                            }).ToList(),
                        lstPropertySubPropertyIdsForPMSFIds =
                            PM.ProductModelStock.ProductModelStockPropertySubProperties.Select(x => x.ID).ToList(),
                        lstPMPSIds = PM.ProductModelStock.ProductModelStockPropertySubProperties.Select(PMSPS => new ProductModelInBasketPropertySubPropertyIdsDto
                        {
                            PropertyId = PMSPS.PropertySubProperty.PropertyId,
                            PropertyName = PMSPS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                PMSPS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                PMSPS.PropertySubProperty.Property.Name,
                            SubPropertyName = PMSPS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                PMSPS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                PMSPS.PropertySubProperty.SubProperty.Name
                        }).ToList(),
                        Off = PM.ProductModelStock.ProductModel.ProductModelOffInDates.Where(x => (x.FromDate <= DateTime.Now && x.ToDate > DateTime.Now)
                                && (x.UseFor.Name.ToLower() == "store" || x.UseFor.Name.ToLower() == "allsystem"))
                            .OrderBy(x => x.Unit.Order).Select(xx => new OffProductModelStockForBascketWithUserIdDto
                            {
                                lstOffs = xx.ProductModelOffInDateDetailsOffs.Select(PMOffs => new PMOffForBascketWithUserIdDto
                                {
                                    OffTypeName = PMOffs.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                        PMOffs.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                        PMOffs.OffType.Name,
                                    OffValue = PMOffs.OffValue,
                                    Value = PMOffs.Value
                                }).OrderBy(x => x.OffValue).ToList(),
                                lstGifts = xx.ProductModelOffInDateDetailsGifts
                                    .Select(PMGifts => new ProductModelGiftForBascketWithUserIdDto
                                    {
                                        Value = PMGifts.Value,
                                        lstGiftValues = PMGifts.ProductModelOffInDateDetailsGiftValues
                                            .Select(GiftValues => new GiftValuesForBascketWithUserIdDto
                                            {
                                                ProductModelName = GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                                    GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                                    GiftValues.ProductModel.Name,
                                                UnitName = GiftValues.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                                    GiftValues.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                                    GiftValues.Unit.Name,
                                                Value = GiftValues.Value,
                                            }).ToList(),
                                        //UnitId = PMGifts.UnitId,
                                    }).ToList(),
                                UnitName = xx.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                    xx.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                    xx.Unit.Name,
                                UnitBaseName = xx.Unit.Name,
                            }).FirstOrDefault(),
                    }).ToList(),
                }).AsEnumerable().FirstOrDefault();
        decimal AllPrice = 0;
        if (BascketFavoriteStoreProductModels != null)
        {
            foreach (var item in BascketFavoriteStoreProductModels.lstPM)
            {
                decimal dItemPrice = 0;
                item.lstPMPS = GetPropertySubPropertyNames(item.lstPMPSIds);
                dItemPrice = item.dStoreSellPrice * item.Count;
                AllPrice += dItemPrice;
                item.FinalPrice = dItemPrice;
            }

            BascketFavoriteStoreProductModels.AllPrice = AllPrice;
        }

        return new ResultDto<UserBasketForStoreWithUserIdDto>
        {
            Data = BascketFavoriteStoreProductModels,
            IsSuccess = true,
            ListCount = 1,
            Message = "The list was returned correctly",
        };
    }
}
