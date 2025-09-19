using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;

public class StoreGetProductModelWithAdditionalCodeService(IDataBaseContext context) : IStoreGetProductModelWithAdditionalCodeService
{
    private IDataBaseContext _context = context;


    private List<ProductModelWithAdditionalCodePropertySubPropertyStringDto>
        GetPropertySubPropertyNames(List<ProductModelWithAdditionalCodePropertySubPropertyIdsDto> lstPSIds, Guid LanguageId)
    {
        List<ProductModelWithAdditionalCodePropertySubPropertyDto> lstPMPS =
            new List<ProductModelWithAdditionalCodePropertySubPropertyDto>();
        foreach (var item in lstPSIds)
        {
            ProductModelWithAdditionalCodePropertySubPropertyDto PS
                = new ProductModelWithAdditionalCodePropertySubPropertyDto();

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

        List<ProductModelWithAdditionalCodePropertySubPropertyStringDto> lstPMPSString =
            new List<ProductModelWithAdditionalCodePropertySubPropertyStringDto>();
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
            ProductModelWithAdditionalCodePropertySubPropertyStringDto PSString =
                new ProductModelWithAdditionalCodePropertySubPropertyStringDto();
            PSString.PropertyName = P.PropertyName;
            PSString.SubPropertyNames = SubPropertys;
            lstPMPSString.Add(PSString);
        }
        return lstPMPSString;
    }

    private List<string> GetAllParent(clsCategory Category, List<string> lst, Guid LanguageId)
    {
        string strCategoryName = Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
            Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : Category.Name;
        if (Category.ParentId != null)
        {
            lst.Add(strCategoryName);
            GetAllParent(Category.Category, lst, LanguageId);
        }
        else
            lst.Add(strCategoryName);
        return lst;
    }

    public ResultDto<ResultGetProductModelWithAdditionalCodeDto> StoreGetProductModelAdditionalCode(RequestGetProductModelWithAdditionalCodeDto request)
    {
        Guid LanguageId = _context.BaseInfos.Where(x => x.Name.ToLower() == request.LangName.ToLower()).FirstOrDefault().ID;
        ResultGetProductModelWithAdditionalCodeDto ResultProductModel = _context.ProductModels
            .Where(p => p.AdditionalCode == request.AdditionalCode)
            .Select(x => new ResultGetProductModelWithAdditionalCodeDto()
            {
                CategoryId = x.Product.CategoryId,
                ProductName = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Product.Name,
                Name = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    x.Name.ToLower() == "withoutmodel" ? "" : x.Name,
                BrandFileName = x.Product.Brand.BrandMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
                BrandFilePath = x.Product.Brand.BrandMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
                BrandName = x.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    x.Product.Brand.Name,
                Description = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description : x.Description,
                AdditionalCode = x.AdditionalCode,
                lstProductModelUnitForStoreProductDetails = x.ProductModelUnits
                    .Where(xx => xx.IsActive == true).OrderBy(xx => xx.Level)
                    .Select(PMU => new ProductModelUnitForStoreProductDetailsDto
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
                lstImages = x.ProductModelMedias == null ? null : x.ProductModelMedias.OrderBy(x => x.Order).Select(Img => new ProductModelWithAdditionalCodeImagesDto
                {
                    FileName = Img.Media.FileName,
                    FilePath = Img.Media.FilePath,
                    MediaTypeName = Img.Media.MediaType.Name,
                }).ToList(),
                lstPMPSIds = x.ProductModelPropertySubProperties == null ? null : x.ProductModelPropertySubProperties
                    .Select(PSIds => new ProductModelWithAdditionalCodePropertySubPropertyIdsDto
                    {
                        PropertyId = PSIds.PropertySubProperty.PropertyId,
                        PropertyName = PSIds.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            PSIds.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            PSIds.PropertySubProperty.Property.Name,
                        SubPropertyName = PSIds.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            PSIds.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            PSIds.PropertySubProperty.SubProperty.Name,
                    }).ToList(),
                Off = x.ProductModelOffInDates.Where(x => x.FromDate <= DateTime.Now && x.ToDate > DateTime.Now
                                               && (x.UseFor.Name.ToLower() == "store" || x.UseFor.Name.ToLower() == "allsystem"))
                    .OrderBy(x => x.Unit.Order)
                    .Select(xx => new OffProductModelStockForGetProductModelWithAdditionalCodeDto
                    {
                        lstOffs = xx.ProductModelOffInDateDetailsOffs.Select(PMOffs => new PMOffForGetProductModelWithAdditionalCodeDto
                        {
                            Value = PMOffs.Value,
                            OffValue = PMOffs.OffValue,
                            OffTypeName = PMOffs.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                PMOffs.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                PMOffs.OffType.Name,
                        }).OrderBy(x => x.Value).ToList(),
                        lstGifts = xx.ProductModelOffInDateDetailsGifts
                            .Select(PMGifts => new ProductModelGiftForGetProductModelWithAdditionalCodeDto
                            {
                                lstGiftValues = PMGifts.ProductModelOffInDateDetailsGiftValues
                                    .Select(GiftValues => new GiftValuesForGetProductModelWithAdditionalCodeDto
                                    {
                                        ProductModelName = GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                            GiftValues.ProductModel.Name,
                                        UnitName = GiftValues.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            GiftValues.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                            GiftValues.Unit.Name,
                                        Value = GiftValues.Value
                                    }).ToList(),
                                //UnitName=PMGifts.Unit.Name,
                                Value = PMGifts.Value
                            }).ToList(),
                        UnitName = xx.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            xx.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            xx.Unit.Name,
                    }).FirstOrDefault(),
                lstProductModelStockForStore = x.ProductModelStocks.Where(x => x.StockCount > 0)
                    .Select(PMS => new ProductModelStockForStoreProductDetailsDto
                    {
                        ProductModelPrice = PMS.MainSellPrice,//PMS.ProductModelStockStoreSellPriceHistories.Where(x => x.IsActive == true).FirstOrDefault().StoreSellPrice,
                        ProductDate = PMS.ProductDate,
                        ExpireDate = PMS.ExpireDate,
                        StorehouseId = PMS.StorehouseId,
                        StockCount = PMS.StockCount,
                        //StoreSellPrice = string.Format("{0:#,###0.#}", (long)PMS.ProductModelStockStoreSellPriceHistories.Where(x => x.IsActive == true).FirstOrDefault().StoreSellPrice),
                        lstPMPSOnlyIds = PMS.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
                        lstPropertySubPropertyIds =
                            PMS.ProductModelStockPropertySubProperties.Select(xx => new ProductModelWithAdditionalCodePropertySubPropertyIdsDto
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
            }).AsSplitQuery().FirstOrDefault();

        clsCategory Category = _context.Categories.Include(x => x.CategoryTranslates)
            .Where(Cat => Cat.ID == ResultProductModel.CategoryId || Cat.Children.Any(m => Cat.ID == m.ParentId))
            .ToList().FirstOrDefault(x => x.ID == ResultProductModel.CategoryId);

        List<string> lst = new List<string>();
        lst = GetAllParent(Category, lst, LanguageId);
        string strName = "";
        if (lst.Count > 1)
        {
            for (int i = lst.Count - 1; i >= 0; i--)
            {
                if ((i - 1) < 0)
                    strName += lst[i];
                else
                    strName += lst[i] + " / ";
            }
        }

        ResultProductModel.lstPMPS = GetPropertySubPropertyNames(ResultProductModel.lstPMPSIds, LanguageId);
        ResultProductModel.CategoryName = strName;
        foreach (var item in ResultProductModel.lstProductModelStockForStore)
        {
            item.lstPropertySubPropertyNames = GetPropertySubPropertyNames(item.lstPropertySubPropertyIds, LanguageId);
        }
        return new ResultDto<ResultGetProductModelWithAdditionalCodeDto>()
        {
            IsSuccess = true,
            Message = "The record found",
            Data = ResultProductModel
        };
    }
}