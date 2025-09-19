using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetAllProductModelStock;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelWithCategoryIdForInsertProductModelStock;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelStock;

public class GetAllProductModelStockService : IGetAllProductModelStockService
{
    private IDataBaseContext _context;
    public GetAllProductModelStockService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllProductModelStockDto>> GetAllProductModelStock(RequestGetAllProductModelStockDto Request,string LangId)
    {
        Guid LanguageId = Guid.Parse(LangId);
        if (Request.BrandId != null)
        {
            int rowsCount = 0;
            var qryGetAllProduct = _context.ProductModelStocks.OrderByDescending(x => x.ProductModel.Product.InsertDateTime)
                .Where(x => x.ProductModel.Product.BrandId == Request.BrandId && x.ProductModel.Product.IsActive == true)
                .Select(x => new ResultGetAllProductModelStockDto()
                {
                    ProductModelStockId=x.ID,
                    ProductId = x.ProductModel.Product.ID,
                    ProductModelId = x.ProductModelId,
                    ProductModelMediaId = x.ProductModel.ProductModelMedias != null ?
                        x.ProductModel.ProductModelMedias.Select(x => x.ID).FirstOrDefault() : null,
                    CategoryName = x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Product.Category.Name,
                    ProductName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Product.Name,
                    ProductDescription = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                        x.ProductModel.Product.Description,
                    AdditionalCode = x.ProductModel.AdditionalCode,
                    Code = x.ProductModel.MainBarcode,
                    SellPrice = x.MainSellPrice,
                    ProductDate=x.ProductDate,
                    ExpireDate=x.ExpireDate,
                    //StorehouseName=x.Storehouse.Name,
                    StockCount = x.StockCount,
                    BrandName = x.ProductModel.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                x.ProductModel.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.ProductModel.Product.Brand.Name,
                    ProductModelName = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Name.ToLower() == "withoutmodel" ? "" : x.ProductModel.Name,
                    ProductModelDescription = x.ProductModel.Description,
                    ActivePMSOD = x.ProductModel.ProductModelOffInDates
                        .Select(ActivePMSOD => new ActivePModelStockOffInDateDto
                        { 
                            PModelStockOffInDateId = ActivePMSOD.ID,
                            FromDate = ActivePMSOD.FromDate,
                            ToDate = ActivePMSOD.ToDate,
                            UnitName = ActivePMSOD.Unit.Name,
                            UseForName = ActivePMSOD.UseFor.Name,
                            lstOffs = ActivePMSOD.ProductModelOffInDateDetailsOffs
                                .Select(PMOffs => new PMOffForGetAllProductModelStockDto
                                {
                                    PMOffId=PMOffs.ID,
                                    OffTypeName = PMOffs.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                        PMOffs.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                        PMOffs.OffType.Name,
                                    OffValue = PMOffs.OffValue,
                                    Value = PMOffs.Value,
                                }).OrderBy(x => x.Value).ToList(),
                            lstGifts = ActivePMSOD.ProductModelOffInDateDetailsGifts.Select(PMGifts => new ProductModelGiftForGetAllProductModelStockDto
                            {
                                PMGiftId = PMGifts.ID,
                                lstGiftValues = PMGifts.ProductModelOffInDateDetailsGiftValues.Select(GiftValues => new GiftValuesForStoreGetAllProductModelStockForOffDto
                                {
                                    Value = GiftValues.Value,
                                    UnitName = GiftValues.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                        GiftValues.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                        GiftValues.Unit.Name,
                                    ProductModelName = GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                        GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                        GiftValues.ProductModel.Name.ToLower() == "withoutmodel" ? "" : GiftValues.ProductModel.Name,
                                }).OrderBy(x => x.Value).ToList(),
                                Value = PMGifts.Value
                            }).OrderBy(x => x.Value).ToList(),
                        }).ToList(),
                    lstPropertySubProperties = x.ProductModel.ProductModelPropertySubProperties
                        .Select(PS => new PropertySubPropertyForInsertProductModelStockDto
                        {
                            PropertySubPropertyId = PS.PropertySubPropertyId,
                            PropertyId = PS.PropertySubProperty.PropertyId,
                            PropertyName = PS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                PS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                PS.PropertySubProperty.Property.Name,
                            SubPropertyName = PS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                PS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                PS.PropertySubProperty.SubProperty.Name
                        }).ToList(),
                }).AsQueryable();
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllProductModelStockDto> lstAllProducts = new List<ResultGetAllProductModelStockDto>();
            if (qryGetAllProduct != null)
            {
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryGetAllProduct = qryGetAllProduct
                        .Where(x => x.ProductName.Contains(strSearchValue) || x.ProductDescription.Contains(strSearchValue)
                                                                           || x.Code.Contains(strSearchValue) || x.AdditionalCode.Contains(strSearchValue) || x.ProductModelName.Contains(strSearchValue) || x.ProductModelDescription.Contains(strSearchValue));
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
                                qryGetAllProduct = qryGetAllProduct.Where(x => x.Code.Contains(strSearchValue) || x.AdditionalCode.Contains(strSearchValue));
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
                }

                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllProductModelStockDto>>()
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
                return new ResultDto<List<ResultGetAllProductModelStockDto>>()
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
                var qryGetAllProduct = _context.ProductModelStocks.OrderByDescending(x => x.ProductModel.Product.InsertDateTime)
                    .Where(x => x.ProductModel.Product.CategoryId == Request.CategoryId && x.ProductModel.Product.IsActive == true)
                    .Select(x => new ResultGetAllProductModelStockDto()
                    {
                        ProductModelStockId = x.ID,
                        ProductId = x.ProductModel.Product.ID,
                        ProductModelId = x.ProductModelId,
                        ProductModelMediaId = x.ProductModel.ProductModelMedias != null ?
                            x.ProductModel.ProductModelMedias.Select(x => x.ID).FirstOrDefault() : null,
                        CategoryName = x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            x.ProductModel.Product.Category.Name,
                        ProductName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            x.ProductModel.Product.Name,
                        ProductDescription = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                            x.ProductModel.Product.Description,
                        AdditionalCode = x.ProductModel.AdditionalCode,
                        Code = x.ProductModel.MainBarcode,
                        SellPrice = x.MainSellPrice,
                        ProductDate = x.ProductDate,
                        ExpireDate = x.ExpireDate,
                        StorehouseName = x.Storehouse.Name,
                        StockCount = x.StockCount,
                        BrandName = x.ProductModel.Product.Brand.Name,
                        ProductModelName = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            x.ProductModel.Name.ToLower() == "withoutmodel" ? "" : x.ProductModel.Name,
                        ProductModelDescription = x.ProductModel.Description,
                        ActivePMSOD = x.ProductModel.ProductModelOffInDates
                            .Select(ActivePMSOD => new ActivePModelStockOffInDateDto
                            {
                                PModelStockOffInDateId = ActivePMSOD.ID,
                                FromDate = ActivePMSOD.FromDate,
                                ToDate = ActivePMSOD.ToDate,
                                UnitName = ActivePMSOD.Unit.Name,
                                UseForName = ActivePMSOD.UseFor.Name,
                                lstOffs = ActivePMSOD.ProductModelOffInDateDetailsOffs
                                    .Select(PMOffs => new PMOffForGetAllProductModelStockDto
                                    {
                                        PMOffId = PMOffs.ID,
                                        OffTypeName = PMOffs.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            PMOffs.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                            PMOffs.OffType.Name,
                                        OffValue = PMOffs.OffValue,
                                        Value = PMOffs.Value,
                                    }).OrderBy(x => x.Value).ToList(),
                                lstGifts = ActivePMSOD.ProductModelOffInDateDetailsGifts.Select(PMGifts => new ProductModelGiftForGetAllProductModelStockDto
                                {
                                    PMGiftId = PMGifts.ID,
                                    lstGiftValues = PMGifts.ProductModelOffInDateDetailsGiftValues.Select(GiftValues => new GiftValuesForStoreGetAllProductModelStockForOffDto
                                    {
                                        Value = GiftValues.Value,
                                        UnitName = GiftValues.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            GiftValues.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                            GiftValues.Unit.Name,
                                        ProductModelName = GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                            GiftValues.ProductModel.Name.ToLower() == "withoutmodel" ? "" : GiftValues.ProductModel.Name,
                                    }).OrderBy(x => x.Value).ToList(),
                                    Value = PMGifts.Value
                                }).OrderBy(x => x.Value).ToList(),
                            }).ToList(),
                        lstPropertySubProperties = x.ProductModel.ProductModelPropertySubProperties
                            .Select(PS => new PropertySubPropertyForInsertProductModelStockDto
                            {
                                PropertySubPropertyId = PS.PropertySubPropertyId,
                                PropertyId = PS.PropertySubProperty.PropertyId,
                                PropertyName = PS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                    PS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                    PS.PropertySubProperty.Property.Name,
                                SubPropertyName = PS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                    PS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                    PS.PropertySubProperty.SubProperty.Name
                            }).ToList(),
                    }).AsQueryable();
                string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
                string strSearchValue = Request.parameterAndSearchValue.SearchValue;
                List<ResultGetAllProductModelStockDto> lstAllProducts = new List<ResultGetAllProductModelStockDto>();
                if (qryGetAllProduct != null)
                {
                    if (strParameter.Contains("All") || strParameter[0] == "")
                    {
                        qryGetAllProduct = qryGetAllProduct
                            .Where(x => x.ProductName.Contains(strSearchValue) || x.ProductDescription.Contains(strSearchValue)
                                                                               || x.Code.Contains(strSearchValue) || x.AdditionalCode.Contains(strSearchValue) || x.ProductModelName.Contains(strSearchValue) || x.ProductModelDescription.Contains(strSearchValue));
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
                                    qryGetAllProduct = qryGetAllProduct.Where(x => x.Code.Contains(strSearchValue) || x.AdditionalCode.Contains(strSearchValue));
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
                    }

                    string strMessage = "The list was returned correctly";
                    return new ResultDto<List<ResultGetAllProductModelStockDto>>()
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
                    return new ResultDto<List<ResultGetAllProductModelStockDto>>()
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
                return new ResultDto<List<ResultGetAllProductModelStockDto>>()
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
            var qryGetAllProduct = _context.ProductModelStocks.OrderByDescending(x => x.ProductModel.Product.InsertDateTime)
                .Where(x => x.ProductModel.Product.IsActive == true)
                .Select(x => new ResultGetAllProductModelStockDto()
                {
                    ProductModelStockId = x.ID,
                    ProductId = x.ProductModel.Product.ID,
                    ProductModelId = x.ProductModelId,
                    ProductModelMediaId = x.ProductModel.ProductModelMedias != null ?
                        x.ProductModel.ProductModelMedias.Select(x => x.ID).FirstOrDefault() : null,
                    CategoryName = x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Product.Category.Name,
                    ProductName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Product.Name,
                    ProductDescription = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                        x.ProductModel.Product.Description,
                    AdditionalCode = x.ProductModel.AdditionalCode,
                    Code = x.ProductModel.MainBarcode,
                    SellPrice = x.MainSellPrice,
                    ProductDate = x.ProductDate,
                    ExpireDate = x.ExpireDate,
                    StorehouseName = x.Storehouse.Name,
                    StockCount = x.StockCount,
                    BrandName = x.ProductModel.Product.Brand.Name,
                    ProductModelName = x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Name.ToLower() == "withoutmodel" ? "" : x.ProductModel.Name,
                    ProductModelDescription = x.ProductModel.Description,
                    ActivePMSOD = x.ProductModel.ProductModelOffInDates
                        .Select(ActivePMSOD => new ActivePModelStockOffInDateDto
                        {
                            PModelStockOffInDateId = ActivePMSOD.ID,
                            FromDate = ActivePMSOD.FromDate,
                            ToDate = ActivePMSOD.ToDate,
                            UnitName = ActivePMSOD.Unit.Name,
                            UseForName = ActivePMSOD.UseFor.Name,
                            lstOffs = ActivePMSOD.ProductModelOffInDateDetailsOffs
                                .Select(PMOffs => new PMOffForGetAllProductModelStockDto
                                {
                                    PMOffId = PMOffs.ID,
                                    OffTypeName = PMOffs.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                        PMOffs.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                        PMOffs.OffType.Name,
                                    OffValue = PMOffs.OffValue,
                                    Value = PMOffs.Value,
                                }).OrderBy(x => x.Value).ToList(),
                            lstGifts = ActivePMSOD.ProductModelOffInDateDetailsGifts.Select(PMGifts => new ProductModelGiftForGetAllProductModelStockDto
                            {
                                PMGiftId = PMGifts.ID,
                                lstGiftValues = PMGifts.ProductModelOffInDateDetailsGiftValues.Select(GiftValues => new GiftValuesForStoreGetAllProductModelStockForOffDto
                                {
                                    Value = GiftValues.Value,
                                    UnitName = GiftValues.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                        GiftValues.Unit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                        GiftValues.Unit.Name,
                                    ProductModelName = GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                        GiftValues.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                        GiftValues.ProductModel.Name.ToLower() == "withoutmodel" ? "" : GiftValues.ProductModel.Name,
                                }).OrderBy(x => x.Value).ToList(),
                                Value = PMGifts.Value
                            }).OrderBy(x => x.Value).ToList(),
                        }).ToList(),
                    lstPropertySubProperties = x.ProductModel.ProductModelPropertySubProperties
                        .Select(PS => new PropertySubPropertyForInsertProductModelStockDto
                        {
                            PropertySubPropertyId = PS.PropertySubPropertyId,
                            PropertyId = PS.PropertySubProperty.PropertyId,
                            PropertyName = PS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                PS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                PS.PropertySubProperty.Property.Name,
                            SubPropertyName = PS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                PS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                PS.PropertySubProperty.SubProperty.Name
                        }).ToList(),
                }).AsQueryable();
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllProductModelStockDto> lstAllProducts = new List<ResultGetAllProductModelStockDto>();
            if (qryGetAllProduct != null)
            {
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryGetAllProduct = qryGetAllProduct
                        .Where(x => x.ProductName.Contains(strSearchValue) || x.ProductDescription.Contains(strSearchValue)
                                                                           || x.Code.Contains(strSearchValue) || x.AdditionalCode.Contains(strSearchValue) || x.ProductModelName.Contains(strSearchValue) || x.ProductModelDescription.Contains(strSearchValue));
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
                                qryGetAllProduct = qryGetAllProduct.Where(x => x.Code.Contains(strSearchValue) || x.AdditionalCode.Contains(strSearchValue));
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
                }

                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllProductModelStockDto>>()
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
                return new ResultDto<List<ResultGetAllProductModelStockDto>>()
                {
                    Data = null,
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
    }
}