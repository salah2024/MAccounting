using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllProductModelForProductModelOff;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllProductModelForProductModelOff;

public class StoreGetAllProductModelForProductModelOffService : IStoreGetAllProductModelForProductModelOffService
{
    private IDataBaseContext _context;
    public StoreGetAllProductModelForProductModelOffService(IDataBaseContext context)
    {
        _context = context;
    }

    private List<clsCategory> GetAllParent(List<Guid> Ids)
    {
        List<clsCategory> lstCategory = _context.Categories
            .Where(Cat => Ids.Contains(Cat.ID) || Cat.Children.Any(m => Cat.ID == m.ParentId))
            .ToList().Where(x => Ids.Contains(x.ID)).ToList();
        return lstCategory;
    }

    private string GetAllParentString(clsCategory Category, List<string> lst,Guid LanguageId)
    {
        string strCategoryName = Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
            Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : Category.Name;
        if (Category.ParentId != null)
        {
            lst.Add(strCategoryName);
            GetAllParentString(Category.Category, lst,LanguageId);
        }
        else
            lst.Add(strCategoryName);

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
        return strName;
    }

    public ResultDto<List<ResultGetAllProductModelForProductModelOffDto>> 
        StoreGetAllProductModel(RequestGetAllProductModelForProductModelOffDto Request)
    {
        Guid LanguageId = _context.BaseInfos.Where(x => x.Name == "ku-IR").FirstOrDefault().ID;
        if (Request.BrandId != null)
        {
            int rowsCount = 0;
            var qryGetAllProduct = _context.ProductModelStocks
                .Where(x => x.StockCount > 0 && x.ProductModel.Product.BrandId == Request.BrandId
                                             && x.ProductModel.Product.IsActive==true)
                .OrderByDescending(x => x.ProductModel.Product.InsertDateTime).AsQueryable()
                .Select(x => new ResultGetAllProductModelForProductModelOffDto()
                {
                    ProductId = x.ProductModel.ProductId,
                    ProductModelId = x.ProductModelId,
                    ProductName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Product.Name,
                    BrandName = x.ProductModel.Product.Brand.Name,
                    CategoryName = x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Product.Category.Name,
                    CategoryId=x.ProductModel.Product.CategoryId,
                    ProductModelName = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Name.ToLower() == "withoutmodel" ? "" : x.ProductModel.Name,
                    ProductDescription = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                        x.ProductModel.Product.Description,
                    ProductModelDescription = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                        x.ProductModel.Description,
                    ProductModelMediaId = x.ProductModel.ProductModelMedias != null ?
                        x.ProductModel.ProductModelMedias.Select(x => x.ID).FirstOrDefault() : null,
                    AdditionalCode = x.ProductModel.AdditionalCode,
                    Code = x.ProductModel.MainBarcode,
                    ProductModelStockId=x.ID,
                    StockCount = x.StockCount,
                    SellPrice = x.ProductModelStockStoreSellPriceHistories.Where(x => x.IsActive == true).FirstOrDefault() == null ?
                        "0" : string.Format("{0:#,###0.#}", (long) x.ProductModelStockStoreSellPriceHistories.Where(x => x.IsActive == true).FirstOrDefault().StoreSellPrice),
                    ActivePMSOD=x.ProductModel.ProductModelOffInDates
                        .Where(x=>x.FromDate<=DateTime.Now && x.ToDate>DateTime.Now)
                        .Select(ActivePMSOD=>new ActiveProductModelStockOffInDateDto
                        {
                            FromDate = ActivePMSOD.FromDate,
                            ToDate = ActivePMSOD.ToDate,
                            UnitName = ActivePMSOD.Unit.Name,
                            UseForName = ActivePMSOD.UseFor.Name,
                            lstOffs = ActivePMSOD.ProductModelOffInDateDetailsOffs
                                .Select(PMOffs => new PMOffForGetAllProductModelDto
                                {
                                    OffTypeName = PMOffs.OffType.Name,
                                    OffValue = PMOffs.OffValue,
                                    Value = PMOffs.Value,
                                }).OrderBy(x=> x.Value).ToList(),
                            lstGifts = ActivePMSOD.ProductModelOffInDateDetailsGifts.Select(PMGifts => new ProductModelGiftForGetAllProductModelDto
                            {
                                lstGiftValues = PMGifts.ProductModelOffInDateDetailsGiftValues.Select(GiftValues => new GiftValuesForStoreGetAllProductModelForOffDto
                                {
                                    Value = GiftValues.Value,
                                    UnitName = GiftValues.Unit.Name,
                                    ProductModelName = GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                        GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                        GiftValues.ProductModel.Name.ToLower() == "withoutmodel" ? "" : GiftValues.ProductModel.Name,
                                }).OrderBy(x=>x.Value).ToList(),
                                //UnitName = PMGifts.Unit.Name,
                                Value = PMGifts.Value
                            }).OrderBy(x => x.Value).ToList(),
                        }).FirstOrDefault(),
                    lstPropertySubProperties = x.ProductModelStockPropertySubProperties
                        .Select(PS => new PropertySubPropertyForProductModelForGetAllProductModelOffDto
                        {
                            PropertyId = PS.PropertySubProperty.PropertyId,
                            PropertyName = PS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                PS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                PS.PropertySubProperty.Property.Name,
                            SubPropertyName = PS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                PS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                PS.PropertySubProperty.SubProperty.Name,
                        }).ToList(),
                });
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllProductModelForProductModelOffDto> lstAllProducts = new List<ResultGetAllProductModelForProductModelOffDto>();
            if (qryGetAllProduct != null)
            {
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryGetAllProduct = qryGetAllProduct.Where(x => x.ProductName.Contains(strSearchValue) || x.ProductDescription.Contains(strSearchValue)
                        || x.ProductModelName.Contains(strSearchValue) || x.ProductModelDescription.Contains(strSearchValue)
                        || x.Code.Contains(strSearchValue));
                    lstAllProducts = qryGetAllProduct.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "name":
                            {
                                qryGetAllProduct = qryGetAllProduct.Where(x => x.ProductName.Contains(strSearchValue) || x.ProductModelName.Contains(strSearchValue));
                                break;
                            }
                            case "code":
                            {
                                qryGetAllProduct = qryGetAllProduct.Where(x => x.Code.Contains(strSearchValue));
                                break;
                            }
                            case "description":
                            {
                                qryGetAllProduct = qryGetAllProduct.Where(x => x.ProductDescription.Contains(strSearchValue) || x.ProductModelDescription.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    lstAllProducts = qryGetAllProduct.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();

                    List<Guid> lstCategoryIds = new List<Guid>();
                    foreach (var item in lstAllProducts)
                    {
                        lstCategoryIds.Add(item.CategoryId);
                    }

                    List<clsCategory> lstCategories = GetAllParent(lstCategoryIds);
                    foreach (var item in lstAllProducts)
                    {
                        item.CategoryName = GetAllParentString(lstCategories.FirstOrDefault(x => x.ID == item.CategoryId),new List<string>(),LanguageId);
                    }
                }

                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllProductModelForProductModelOffDto>>()
                {
                    Data = lstAllProducts,
                    IsSuccess = true,
                    Message = strMessage,
                    ListCount = rowsCount
                };
            }
            else
            {
                string strMessage = "An error occurred while listing";
                return new ResultDto<List<ResultGetAllProductModelForProductModelOffDto>>()
                {
                    Data = null,
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        else if (Request.CategoryId != null)
        {
            int rowsCount = 0;
            bool blnHasChild = _context.Categories.Any(xx => xx.ParentId == Request.CategoryId);
            if (!blnHasChild)
            {
                var qryGetAllProduct = _context.ProductModelStocks
                    .Where(x => x.StockCount > 0 && x.ProductModel.Product.CategoryId 
                        == Request.CategoryId && x.ProductModel.Product.IsActive == true)
                    .OrderByDescending(x => x.ProductModel.Product.InsertDateTime).AsQueryable()
                    .Select(x => new ResultGetAllProductModelForProductModelOffDto()
                    {
                        ProductId = x.ProductModel.ProductId,
                        ProductModelId = x.ProductModelId,
                        ProductName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            x.ProductModel.Product.Name,
                        BrandName = x.ProductModel.Product.Brand.Name,
                        CategoryName = x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            x.ProductModel.Product.Category.Name,
                        CategoryId = x.ProductModel.Product.CategoryId,
                        ProductModelName = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            x.ProductModel.Name.ToLower() == "withoutmodel" ? "" : x.ProductModel.Name,
                        ProductDescription = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                            x.ProductModel.Product.Description,
                        ProductModelDescription = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                            x.ProductModel.Description,
                        ProductModelMediaId = x.ProductModel.ProductModelMedias != null ?
                            x.ProductModel.ProductModelMedias.Select(x => x.ID).FirstOrDefault() : null,
                        AdditionalCode = x.ProductModel.AdditionalCode,
                        Code = x.ProductModel.MainBarcode,
                        ProductModelStockId = x.ID,
                        StockCount = x.StockCount,
                        SellPrice = x.ProductModelStockStoreSellPriceHistories.Where(x => x.IsActive == true).FirstOrDefault() == null ?
                            "0" : string.Format("{0:#,###0.#}", (long)x.ProductModelStockStoreSellPriceHistories.Where(x => x.IsActive == true).FirstOrDefault().StoreSellPrice),
                        ActivePMSOD = x.ProductModel.ProductModelOffInDates
                            .Where(x => x.FromDate <= DateTime.Now && x.ToDate > DateTime.Now)
                            .Select(ActivePMSOD => new ActiveProductModelStockOffInDateDto
                            {
                                FromDate = ActivePMSOD.FromDate,
                                ToDate = ActivePMSOD.ToDate,
                                UnitName = ActivePMSOD.Unit.Name,
                                UseForName = ActivePMSOD.UseFor.Name,
                                lstOffs = ActivePMSOD.ProductModelOffInDateDetailsOffs
                                    .Select(PMOffs => new PMOffForGetAllProductModelDto
                                    {
                                        OffTypeName = PMOffs.OffType.Name,
                                        OffValue = PMOffs.OffValue,
                                        Value = PMOffs.Value,
                                    }).OrderBy(x => x.Value).ToList(),
                                lstGifts = ActivePMSOD.ProductModelOffInDateDetailsGifts.Select(PMGifts => new ProductModelGiftForGetAllProductModelDto
                                {
                                    lstGiftValues = PMGifts.ProductModelOffInDateDetailsGiftValues.Select(GiftValues => new GiftValuesForStoreGetAllProductModelForOffDto
                                    {
                                        Value = GiftValues.Value,
                                        UnitName = GiftValues.Unit.Name,
                                        ProductModelName = GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                            GiftValues.ProductModel.Name.ToLower() == "withoutmodel" ? "" : GiftValues.ProductModel.Name,
                                    }).OrderBy(x => x.Value).ToList(),
                                    //UnitName = PMGifts.Unit.Name,
                                    Value = PMGifts.Value
                                }).OrderBy(x => x.Value).ToList(),
                            }).FirstOrDefault(),
                        lstPropertySubProperties = x.ProductModelStockPropertySubProperties
                            .Select(PS => new PropertySubPropertyForProductModelForGetAllProductModelOffDto
                            {
                                PropertyId = PS.PropertySubProperty.PropertyId,
                                PropertyName = PS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                    PS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                    PS.PropertySubProperty.Property.Name,
                                SubPropertyName = PS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                    PS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                    PS.PropertySubProperty.SubProperty.Name,
                            }).ToList(),
                    });
                string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
                string strSearchValue = Request.parameterAndSearchValue.SearchValue;
                List<ResultGetAllProductModelForProductModelOffDto> lstAllProducts = new List<ResultGetAllProductModelForProductModelOffDto>();
                if (qryGetAllProduct != null)
                {
                    if (strParameter.Contains("All") || strParameter[0] == "")
                    {
                        qryGetAllProduct = qryGetAllProduct.Where(x => x.ProductName.Contains(strSearchValue) || x.ProductDescription.Contains(strSearchValue)
                            || x.ProductModelName.Contains(strSearchValue) || x.ProductModelDescription.Contains(strSearchValue)
                            || x.Code.Contains(strSearchValue));
                        lstAllProducts = qryGetAllProduct.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                    }
                    else
                    {
                        foreach (var item in strParameter)
                        {
                            switch (item.ToLower())
                            {
                                case "name":
                                {
                                    qryGetAllProduct = qryGetAllProduct.Where(x => x.ProductName.Contains(strSearchValue) || x.ProductModelName.Contains(strSearchValue));
                                    break;
                                }
                                case "code":
                                {
                                    qryGetAllProduct = qryGetAllProduct.Where(x => x.Code.Contains(strSearchValue));
                                    break;
                                }
                                case "description":
                                {
                                    qryGetAllProduct = qryGetAllProduct.Where(x => x.ProductDescription.Contains(strSearchValue) || x.ProductModelDescription.Contains(strSearchValue));
                                    break;
                                }
                                default:
                                    break;
                            }
                        }
                        lstAllProducts = qryGetAllProduct.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();

                        List<Guid> lstCategoryIds = new List<Guid>();
                        foreach (var item in lstAllProducts)
                        {
                            lstCategoryIds.Add(item.CategoryId);
                        }

                        List<clsCategory> lstCategories = GetAllParent(lstCategoryIds);
                        foreach (var item in lstAllProducts)
                        {
                            item.CategoryName = GetAllParentString(lstCategories.FirstOrDefault(x => x.ID == item.CategoryId), new List<string>(),LanguageId);
                        }
                    }

                    string strMessage = "The list was returned correctly";
                    return new ResultDto<List<ResultGetAllProductModelForProductModelOffDto>>()
                    {
                        Data = lstAllProducts,
                        IsSuccess = true,
                        Message = strMessage,
                        ListCount = rowsCount
                    };
                }
                else
                {
                    string strMessage = "An error occurred while listing";
                    return new ResultDto<List<ResultGetAllProductModelForProductModelOffDto>>()
                    {
                        Data = null,
                        IsSuccess = false,
                        Message = strMessage,
                    };
                }
            }
            else
            {
                string strMessage = "the category selected not node";
                return new ResultDto<List<ResultGetAllProductModelForProductModelOffDto>>()
                {
                    Data = null,
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        else
        {
            int rowsCount = 0;
            var qryGetAllProduct = _context.ProductModelStocks.Where(x=>x.StockCount>0)
                .OrderByDescending(x => x.ProductModel.Product.InsertDateTime).AsQueryable()
                .Select(x => new ResultGetAllProductModelForProductModelOffDto()
                {
                    ProductId = x.ProductModel.ProductId,
                    ProductModelId = x.ProductModelId,
                    ProductName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Product.Name,
                    BrandName = x.ProductModel.Product.Brand.Name,
                    CategoryName = x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Product.Category.Name,
                    CategoryId = x.ProductModel.Product.CategoryId,
                    ProductModelName = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Name.ToLower() == "withoutmodel" ? "" : x.ProductModel.Name,
                    ProductDescription = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                        x.ProductModel.Product.Description,
                    ProductModelDescription = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                        x.ProductModel.Description,
                    ProductModelMediaId = x.ProductModel.ProductModelMedias != null ?
                        x.ProductModel.ProductModelMedias.Select(x => x.ID).FirstOrDefault() : null,
                    AdditionalCode = x.ProductModel.AdditionalCode,
                    Code = x.ProductModel.MainBarcode,
                    ProductModelStockId = x.ID,
                    StockCount = x.StockCount,
                    SellPrice = x.ProductModelStockStoreSellPriceHistories.Where(x => x.IsActive == true).FirstOrDefault() == null ?
                        "0" : string.Format("{0:#,###0.#}", (long)x.ProductModelStockStoreSellPriceHistories.Where(x => x.IsActive == true).FirstOrDefault().StoreSellPrice),
                    ActivePMSOD = x.ProductModel.ProductModelOffInDates
                        .Where(x => x.FromDate <= DateTime.Now && x.ToDate > DateTime.Now)
                        .Select(ActivePMSOD => new ActiveProductModelStockOffInDateDto
                        {
                            FromDate = ActivePMSOD.FromDate,
                            ToDate = ActivePMSOD.ToDate,
                            UnitName = ActivePMSOD.Unit.Name,
                            UseForName = ActivePMSOD.UseFor.Name,
                            lstOffs = ActivePMSOD.ProductModelOffInDateDetailsOffs
                                .Select(PMOffs => new PMOffForGetAllProductModelDto
                                {
                                    OffTypeName = PMOffs.OffType.Name,
                                    OffValue = PMOffs.OffValue,
                                    Value = PMOffs.Value,
                                }).OrderBy(x => x.Value).ToList(),
                            lstGifts = ActivePMSOD.ProductModelOffInDateDetailsGifts.Select(PMGifts => new ProductModelGiftForGetAllProductModelDto
                            {
                                lstGiftValues = PMGifts.ProductModelOffInDateDetailsGiftValues.Select(GiftValues => new GiftValuesForStoreGetAllProductModelForOffDto
                                {
                                    Value = GiftValues.Value,
                                    UnitName = GiftValues.Unit.Name,
                                    ProductModelName = GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                        GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                        GiftValues.ProductModel.Name.ToLower() == "withoutmodel" ? "" : GiftValues.ProductModel.Name,
                                }).OrderBy(x => x.Value).ToList(),
                                //UnitName = PMGifts.Unit.Name,
                                Value = PMGifts.Value
                            }).OrderBy(x => x.Value).ToList(),
                        }).FirstOrDefault(),
                    lstPropertySubProperties = x.ProductModelStockPropertySubProperties
                        .Select(PS => new PropertySubPropertyForProductModelForGetAllProductModelOffDto
                        {
                            PropertyId = PS.PropertySubProperty.PropertyId,
                            PropertyName = PS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                PS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                PS.PropertySubProperty.Property.Name,
                            SubPropertyName = PS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                PS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                PS.PropertySubProperty.SubProperty.Name,
                        }).ToList(),
                });
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllProductModelForProductModelOffDto> lstAllProducts = new List<ResultGetAllProductModelForProductModelOffDto>();
            if (qryGetAllProduct != null)
            {
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryGetAllProduct = qryGetAllProduct.Where(x => x.ProductName.Contains(strSearchValue) || x.ProductDescription.Contains(strSearchValue)
                        || x.ProductModelName.Contains(strSearchValue) || x.ProductModelDescription.Contains(strSearchValue)
                        || x.Code.Contains(strSearchValue));
                    lstAllProducts = qryGetAllProduct.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "name":
                            {
                                qryGetAllProduct = qryGetAllProduct.Where(x => x.ProductName.Contains(strSearchValue) || x.ProductModelName.Contains(strSearchValue));
                                break;
                            }
                            case "code":
                            {
                                qryGetAllProduct = qryGetAllProduct.Where(x => x.Code.Contains(strSearchValue));
                                break;
                            }
                            case "description":
                            {
                                qryGetAllProduct = qryGetAllProduct.Where(x => x.ProductDescription.Contains(strSearchValue) || x.ProductModelDescription.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    lstAllProducts = qryGetAllProduct.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();

                    List<Guid> lstCategoryIds = new List<Guid>();
                    foreach (var item in lstAllProducts)
                    {
                        lstCategoryIds.Add(item.CategoryId);
                    }

                    List<clsCategory> lstCategories = GetAllParent(lstCategoryIds);
                    foreach (var item in lstAllProducts)
                    {
                        item.CategoryName = GetAllParentString(lstCategories.FirstOrDefault(x => x.ID == item.CategoryId), new List<string>(),LanguageId);
                    }
                }

                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllProductModelForProductModelOffDto>>()
                {
                    Data = lstAllProducts,
                    IsSuccess = true,
                    Message = strMessage,
                    ListCount = rowsCount
                };
            }
            else
            {
                string strMessage = "An error occurred while listing";
                return new ResultDto<List<ResultGetAllProductModelForProductModelOffDto>>()
                {
                    Data = null,
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
    }
}