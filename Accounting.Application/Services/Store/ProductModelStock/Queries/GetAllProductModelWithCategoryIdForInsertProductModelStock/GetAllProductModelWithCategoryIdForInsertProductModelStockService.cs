using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetAllProductModelWithCategoryIdForInsertProductModelStock;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetAllProductModelWithCategoryIdForInsertProductModelStock;



public class GetAllProductModelWithCategoryIdForInsertProductModelStockService : IGetAllProductModelWithCategoryIdForInsertProductModelStockService
{
    private IDataBaseContext _context;
    public GetAllProductModelWithCategoryIdForInsertProductModelStockService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetProductWithCategoryIdForInsertProductModelStockDto>>
        GetAllProductModelWithCategoryIdForInsertProductModelStock(RequestGetProductWithCategoryIdForInsertProductModelStockDto Request,string LangId)
    {
        Guid LanguageId = Guid.Parse(LangId); 
        if (Request.BrandId != null)
        {
            int rowsCount = 0;
            var qryGetAllProduct = _context.ProductModels.OrderByDescending(x => x.Product.InsertDateTime)
                .Where(x => x.Product.BrandId == Request.BrandId && x.Product.IsActive == true)
                .Select(x => new ResultGetProductWithCategoryIdForInsertProductModelStockDto()
                {
                    ProductId = x.Product.ID,
                    ProductModelId=x.ID,
                    CategoryName = x.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.Product.Category.Name,
                    ProductName = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.Product.Name,
                    ProductDescription = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                        x.Product.Description,
                    AdditionalCode = x.AdditionalCode,
                    Code = x.MainBarcode,
                    BrandName = x.Product.Brand.Name,
                    ProductModelName = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.Name.ToLower() == "withoutmodel" ? "" : x.Name,
                    ProductModelDescription = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                        x.Name.ToLower() == "withoutmodel" ? "" : x.Description,
                    lstPropertySubProperties = x.ProductModelPropertySubProperties
                        .Select(PS => new PropertySubPropertyForInsertProductModelStockDto
                        {
                            PropertySubPropertyId=PS.PropertySubPropertyId,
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
            List<ResultGetProductWithCategoryIdForInsertProductModelStockDto> lstAllProducts = new List<ResultGetProductWithCategoryIdForInsertProductModelStockDto>();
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
                return new ResultDto<List<ResultGetProductWithCategoryIdForInsertProductModelStockDto>>()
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
                return new ResultDto<List<ResultGetProductWithCategoryIdForInsertProductModelStockDto>>()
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
                var qryGetAllProduct = _context.ProductModels.OrderByDescending(x => x.Product.InsertDateTime)
                    .Where(x => x.Product.CategoryId == Request.CategoryId && x.Product.IsActive == true)
                    .Select(x => new ResultGetProductWithCategoryIdForInsertProductModelStockDto()
                    {
                        ProductId = x.Product.ID,
                        ProductModelId = x.ID,
                        CategoryName = x.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            x.Product.Category.Name,
                        ProductName = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            x.Product.Name,
                        ProductDescription = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                            x.Product.Description,
                        AdditionalCode = x.AdditionalCode,
                        Code = x.MainBarcode,
                        BrandName = x.Product.Brand.Name,
                        ProductModelName = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            x.Name.ToLower() == "withoutmodel" ? "" : x.Name,
                        ProductModelDescription = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                            x.Name.ToLower() == "withoutmodel" ? "" : x.Description,
                        lstPropertySubProperties = x.ProductModelPropertySubProperties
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
                List<ResultGetProductWithCategoryIdForInsertProductModelStockDto> lstAllProducts = new List<ResultGetProductWithCategoryIdForInsertProductModelStockDto>();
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
                    return new ResultDto<List<ResultGetProductWithCategoryIdForInsertProductModelStockDto>>()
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
                    return new ResultDto<List<ResultGetProductWithCategoryIdForInsertProductModelStockDto>>()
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
                return new ResultDto<List<ResultGetProductWithCategoryIdForInsertProductModelStockDto>>()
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
            var qryGetAllProduct = _context.ProductModels.OrderByDescending(x => x.Product.InsertDateTime)
                .Where(x => x.Product.IsActive == true)
                .Select(x => new ResultGetProductWithCategoryIdForInsertProductModelStockDto()
                {
                    ProductId = x.Product.ID,
                    ProductModelId = x.ID,
                    CategoryName = x.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.Product.Category.Name,
                    ProductName = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.Product.Name,
                    ProductDescription = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                        x.Product.Description,
                    AdditionalCode = x.AdditionalCode,
                    Code = x.MainBarcode,
                    BrandName = x.Product.Brand.Name,
                    ProductModelName = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.Name.ToLower() == "withoutmodel" ? "" : x.Name,
                    ProductModelDescription = x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description :
                        x.Name.ToLower() == "withoutmodel" ? "" : x.Description,
                    lstPropertySubProperties = x.ProductModelPropertySubProperties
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
            List<ResultGetProductWithCategoryIdForInsertProductModelStockDto> lstAllProducts = new List<ResultGetProductWithCategoryIdForInsertProductModelStockDto>();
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
                return new ResultDto<List<ResultGetProductWithCategoryIdForInsertProductModelStockDto>>()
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
                return new ResultDto<List<ResultGetProductWithCategoryIdForInsertProductModelStockDto>>()
                {
                    Data = null,
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
    }
}