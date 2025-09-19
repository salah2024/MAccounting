using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModel.Queries.GetAllProductModel;
using Accounting.Application.Services.Store.Common;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;

public class StoreGetAllProductModelService(IDataBaseContext context) : IStoreGetAllProductModelService
{
    private IDataBaseContext _context = context;


    //private List<string> GetCategoriesName(List<clsCategory> lstCategory,Guid CategoryId, List<string> lst)
    //{
    //    clsCategory Category = new clsCategory();
    //    foreach (var item in lstCategory)
    //    {
    //        if (CategoryId==item.ID)
    //        {
    //            Category = item;
    //        }
    //    }
    //   return GetAllParent(Category, lst);
    //}
    //private List<string> GetAllParent(clsCategory Category, List<string> lst)
    //{
    //    if (Category.ParentId != null)
    //    {
    //        lst.Add(Category.Name);
    //        GetAllParent(Category.Category, lst);
    //    }
    //    else
    //        lst.Add(Category.Name);
    //    return lst;
    //}

    public ResultDto<List<ProductModelForStoreDto>> StoreGetAllProductModel(RequestStoreGetAllProductModelDto Request)
    {
        //Guid LanguageId = new Guid();
        //if (Request.LangName != null)
        //{
        Guid LanguageId = _context.BaseInfos.Where(x => x.Name.ToLower() == Request.LangName.ToLower()).FirstOrDefault().ID;
        //}
        //else
        //{
        //    LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        //}
        var AllProductModel = _context.ProductModels
            .Select(x => new ProductModelForStoreDto
            {
                CategoryId = x.Product.CategoryId,
                AllCategoryIds = x.Product.ProductCategories.Select(x => x.CategoryId).ToList(),
                AllGuildIds = x.Product.ProductsGuilds.Select(x => x.GuildId).ToList(),
                AdditionalCode = x.AdditionalCode,
                CategoryName = x.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Product.Category.Name,
                ProductModelShowName = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    x.Product.Name + " - " +
                    (x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.Name.ToLower() != "withoutmodel" ? " " + x.Name : ""),
                ProductId = x.ProductId,
                ProductModelId = x.ID,
                ProductName = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    x.Product.Name,
                ProductDescription = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                    x.Product.Description,
                ProductModelName = x.Name,
                BrandFileName = x.Product.Brand.BrandMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
                BrandFilePath = x.Product.Brand.BrandMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
                BrandName = x.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Product.Brand.Name,
                BrandId = x.Product.BrandId,
                ProductModelDescription = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                    x.Description,
                FileName = x.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
                FilePath = x.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
                MediaTypeName = x.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.MediaType.Name,
                lstTranslateShowName = x.Product.ProductTranslates.Select(Pro => new ProductModelTranslateForStoreDto
                {
                    ProductTranslate = Pro.Name,
                    ProductModelTranslate
                        = x.ProductModelTranslates.Where(xx => xx.LanguageId == Pro.LanguageId).FirstOrDefault() != null ?
                            x.ProductModelTranslates.Where(xx => xx.LanguageId == Pro.LanguageId).FirstOrDefault().Name : null
                }).ToList(),
                lstProductModelUnitForStoreGetAllProductModels = x.ProductModelUnits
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
                lstPropertySubPropertyIds = x.ProductModelPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsDto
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
                lstProductModelStockForStore = x.ProductModelStocks.Where(x => x.StockCount > 0)
                    .Select(PMS => new ProductModelStockForStoreDto
                    {
                        ProductModelId = PMS.ProductModelId,
                        ProductDate = PMS.ProductDate,
                        ExpireDate = PMS.ExpireDate,
                        StorehouseId = PMS.StorehouseId,
                        StockCount = PMS.StockCount,
                        dStoreSellPrice = PMS.MainSellPrice,
                        lstPMPSOnlyIds = PMS.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
                        lstPropertySubPropertyIds =
                            PMS.ProductModelStockPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsDto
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
                    }).ToList(),
            }).OrderBy(x => x.AdditionalCode).AsQueryable();

        if (Request.CategoryId != null && Request.CategoryId != "")
        {
            //List<Guid?> lstCategoryIds = new List<Guid?>();
            //string[] lstCatString = Request.CategoryId.Split(',');
            //lstCategoryIds = GetCategories(lstCatString, lstCategoryIds);
            AllProductModel = AllProductModel.Where(x => x.AllCategoryIds.Contains(Guid.Parse(Request.CategoryId)) || x.CategoryId == Guid.Parse(Request.CategoryId));
        }
        else if (Request.BrandId != null && Request.BrandId != "")
        {
            Guid gBrandId = Guid.Parse(Request.BrandId);
            AllProductModel = AllProductModel.Where(x => x.BrandId == gBrandId);
        }
        else if (Request.ProductId != null)
        {
            AllProductModel = AllProductModel.Where(x => x.ProductId == Request.ProductId);
        }

        if (Request.GuildId != null && Request.GuildId != "")
        {
            AllProductModel = AllProductModel.Where(x => x.AllGuildIds.Contains(Guid.Parse(Request.GuildId)));
        }
        else
        {
            if (Request.UserId != null)
            {
                List<Guid>? lstGuildIds = _context.CustomerPlaceInfoGuilds.Include(x => x.CustomerPlaceInfo).Where(x => x.CustomerPlaceInfo.UserInfoId == Request.UserId).Select(x => x.GuildId).ToList();
                if (lstGuildIds != null)
                {
                    AllProductModel = AllProductModel.Where(x => x.AllGuildIds.Any(x => lstGuildIds.Contains(x)));
                }
            }
        }

        if (Request.OnlyAvailable)
        {
            AllProductModel = AllProductModel.Where(x => x.lstProductModelStockForStore.Count != 0);
        }
        if (Request.MinPrice != null && Request.MaxPrice != null)
        {
            AllProductModel = AllProductModel
                .Where(x => x.lstProductModelStockForStore.FirstOrDefault().dStoreSellPrice > Request.MinPrice
                            && x.lstProductModelStockForStore.FirstOrDefault().dStoreSellPrice < Request.MaxPrice);
        }
        else if (Request.MinPrice != null && Request.MaxPrice == null)
        {
            AllProductModel = AllProductModel
                .Where(x => x.lstProductModelStockForStore.FirstOrDefault().dStoreSellPrice > Request.MinPrice);
        }
        else if (Request.MaxPrice != null && Request.MinPrice == null)
        {
            AllProductModel = AllProductModel
                .Where(x => x.lstProductModelStockForStore.FirstOrDefault().dStoreSellPrice < Request.MaxPrice);
        }
        if (Request.Filter != null)
        {
            AllProductModel = AllProductModel.Where(x => x.ProductModelName.Contains(Request.Filter)
                                                         || x.ProductModelDescription.Contains(Request.Filter)
                                                         || x.ProductName.Contains(Request.Filter)
                                                         || x.ProductDescription.Contains(Request.Filter));
        }

        int rowsCount = 0;
        List<ProductModelForStoreDto> lstPMS =
            AllProductModel.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();

        //List<clsCategory> lstCategory = _context.Categories
        //    .Where(Cat => Cat.Children.Any(m => Cat.ID == m.ParentId)).ToList();

        if (lstPMS != null)
        {
            List<Guid> lstProductModelId = new List<Guid>();
            foreach (var item in lstPMS)
            {
                lstProductModelId.Add(item.ProductModelId);
            }
            List<OffProductModelStockForStoreDto> lstOffs = _context.ProductModelOffInDates.Where(x => lstProductModelId.Contains(x.ProductModelId) && (x.FromDate <= DateTime.Now && x.ToDate > DateTime.Now && (x.UseFor.Name.ToLower() == "store" || x.UseFor.Name.ToLower() == "allsystem")))
                .Select(xx => new OffProductModelStockForStoreDto
                {
                    ProductModelId = xx.ProductModelId,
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
                if (item.lstProductModelStockForStore != null)
                {
                    foreach (var item1 in item.lstProductModelStockForStore)
                    {
                        item1.lstPropertySubPropertyNames = item1.lstPropertySubPropertyIds.Count != 0
                            ? clsStoreCommon.GetPropertySubPropertyNames(item1.lstPropertySubPropertyIds)
                            : new List<GetAllProductModelPropertySubPropertyStringDto>();
                    }
                }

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

        string strMessage = ConstantKeys.ListMessageCorrectly;// "the list was return correctly";
        return new ResultDto<List<ProductModelForStoreDto>>()
        {
            Data = lstPMS,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}
