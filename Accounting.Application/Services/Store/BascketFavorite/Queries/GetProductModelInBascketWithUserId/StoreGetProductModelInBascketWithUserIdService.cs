using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;

public class StoreGetProductModelInBascketWithUserIdService : IStoreGetProductModelInBascketWithUserIdService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public StoreGetProductModelInBascketWithUserIdService(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _appLogService = appLogService;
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
        StoreGetProductModelInBascketWithUserId(StoreGetProductModelInBascketWithUserIdDto Request)
    {
        Guid LanguageId = _context.BaseInfos.Where(x => x.Name.ToLower() == Request.LangName.ToLower()).FirstOrDefault().ID;

        UserBasketForStoreWithUserIdDto BascketFavoriteStoreProductModels =
            _context.UserBascketFavoriteStores.Include(x => x.BascketFavoriteStoreProductModels)
                .Where(x => x.UserInfoId == Request.UserId && x.Confirm == false)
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
                        BrandName = PM.ProductModelStock.ProductModel.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            PM.ProductModelStock.ProductModel.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            PM.ProductModelStock.ProductModel.Product.Brand.Name,
                        FileName = PM.ProductModelStock.ProductModel.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
                        FilePath = PM.ProductModelStock.ProductModel.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
                        MediaTypeName = PM.ProductModelStock.ProductModel.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.MediaType.Name,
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
        //List<string> lstOnlyAdditionalCode = new List<string>();
        //foreach (var item in Request.lstAdditionalCode)
        //{
        //    string[] lstAdditionalCodeSplit = item.Split('_');
        //    lstOnlyAdditionalCode.Add(lstAdditionalCodeSplit[0]);
        //}
        //List<ResultGetProductModelInBascketWithAdditionalCodeDto> Result = _context.ProductModelStocks
        //        .Where(x => lstOnlyAdditionalCode.Contains(x.ProductModel.AdditionalCode))
        //        .Select(item => new ResultGetProductModelInBascketWithAdditionalCodeDto
        //        {
        //            AdditionalCode = item.AdditionalCode,
        //            Id = item.ID,
        //            ProductModelName = item.Name,
        //            ProductName = item.Product.Name,
        //            //MainSellPrice=item.
        //            FileName = item.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
        //            FilePath = item.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
        //            MediaTypeName = item.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.MediaType.Name,
        //            lstPMPSIds = item.ProductModelPropertySubProperties == null ? null : item.ProductModelPropertySubProperties
        //            .Select(PSIds => new ProductModelInBasketPropertySubPropertyIdsDto
        //            {
        //                PropertyId = PSIds.PropertySubProperty.PropertyId,
        //                PropertyName = PSIds.PropertySubProperty.Property.Name,
        //                SubPropertyName = PSIds.PropertySubProperty.SubProperty.Name
        //            }).ToList(),
        //        }).AsEnumerable().Select(item => new ResultGetProductModelInBascketWithAdditionalCodeDto
        //        {
        //            FileName=item.FileName,
        //            FilePath=item.FilePath,
        //            MediaTypeName=item.MediaTypeName,
        //            ProductName = item.ProductName,
        //            ProductModelName = item.ProductModelName,
        //            AdditionalCode = item.AdditionalCode,
        //            Id = item.Id,
        //            lstPMPS = GetPropertySubPropertyNames(item.lstPMPSIds)
        //        }).ToList();
        //foreach (var item in Result)
        //{
        //    foreach (var item1 in Request.lstAdditionalCode)
        //    {
        //        string[] strItemSplit = item1.Split('_');
        //        if (item.AdditionalCode == strItemSplit[0])
        //        {
        //            item.Count = long.Parse(strItemSplit[1].Trim().ToString());
        //            break;
        //        }
        //    }
        //}
        return new ResultDto<UserBasketForStoreWithUserIdDto>
        {
            Data = BascketFavoriteStoreProductModels,
            IsSuccess = true,
            ListCount = 1,
            Message = "The list was returned correctly",
        };
    }
}