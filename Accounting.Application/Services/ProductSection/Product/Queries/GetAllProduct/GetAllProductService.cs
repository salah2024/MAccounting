using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetAllProduct;
using Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategory;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.ProductSection.Product.Queries.GetAllProduct;

public class GetAllProductService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllProductService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();


    //private List<PropertySubPropertyForProductModelInProductListDto>
    //    CreateSetOfSubProperties(List<PropertySubPropertyForProductModelInProductListDto> lstPMForProductList)
    //{
    //    List<PropertySubPropertyForProductModelInProductListDto> lstPSNew =
    //        new List<PropertySubPropertyForProductModelInProductListDto>();
    //    for (int i = 0; i <= lstPMForProductList.Count - 1; i++)
    //    {
    //        PropertySubPropertyForProductModelInProductListDto PS = lstPSNew.Where(x => x.PropertyId == lstPMForProductList[i].PropertyId).FirstOrDefault();
    //        if (PS == null)
    //        {
    //            lstPSNew.Add(new PropertySubPropertyForProductModelInProductListDto
    //            {
    //                PropertyId = lstPMForProductList[i].PropertyId,
    //                PropertyName = lstPMForProductList[i].PropertyName,
    //                SubPropertyName = lstPMForProductList[i].SubPropertyName + ",",
    //            });
    //        }
    //        else
    //        {
    //            PS.SubPropertyName += lstPMForProductList[i].SubPropertyName + ",";
    //        }
    //    }
    //    for (int i = 0; i <= lstPSNew.Count - 1; i++)
    //    {
    //        string[] strPSNew = lstPSNew[i].SubPropertyName.Split(',');
    //        if (strPSNew.Length > 1)
    //        {
    //            string str = "(";
    //            for (int ii = 0; ii < strPSNew.Length - 1; ii++)
    //            {
    //                if ((ii + 1) == (strPSNew.Length - 1))
    //                    str += strPSNew[ii] + ")";
    //                else
    //                    str += strPSNew[ii] + ",";
    //            }
    //            lstPSNew[i].SubPropertyName = str;
    //        }
    //    }
    //    return lstPSNew;
    //}
    public ResultDto<List<ResultGetAllProductDto>> GetAllProductList(RequestGetAllProductDto Request)
    {
        if (Request.BrandId != null)
        {
            int rowsCount = 0;
            var qryGetAllProduct = _context.Products.OrderByDescending(x => x.InsertDateTime)
                .Where(x => x.BrandId == Request.BrandId)
                .Select(x => new ResultGetAllProductDto()
                {
                    lstProductModelForProductList = x.ProductModels.Select(item => new ProductModelForProductListDto
                    {
                        ProductModelName = item.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                            item.Name.ToLower() == "withoutmodel" ? "" : item.Name :
                            item.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                        StockCount = item.ProductModelStocks.FirstOrDefault() != null ? item.ProductModelStocks.First().StockCount : 0,
                        lstPropertySubProperties = item.ProductModelPropertySubProperties
                            .Select(PS => new PropertySubPropertyForProductModelInProductListDto
                            {
                                PropertyId = PS.PropertySubProperty.PropertyId,
                                PropertyName = PS.PropertySubProperty.Property.PropertyTranslates.FirstOrDefault() == null ?
                                    PS.PropertySubProperty.Property.Name :
                                    PS.PropertySubProperty.Property.PropertyTranslates.First().Name,
                                SubPropertyName = PS.PropertySubProperty.SubProperty.SubPropertyTranslates.FirstOrDefault() == null ?
                                    PS.PropertySubProperty.SubProperty.Name :
                                    PS.PropertySubProperty.SubProperty.SubPropertyTranslates.First().Name
                            }).ToList(),
                        KeyWord = item.KeyWord
                    }).ToList(),
                    LstGuildForProductList = x.ProductsGuilds.Select(pg => new ProductGuildForProductListDto()
                    {
                        GuildName = pg.Guild.Name
                    }).ToList(),
                    ProductId = x.ID,
                    ProductMediaId = x.ProductMedias.Select(x => x.ID).FirstOrDefault(),
                    CategoryName = x.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                        x.Category.Name : x.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                    Name = x.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                        x.Name : x.ProductTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                    Description = x.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                        x.Description : x.ProductTranslates.Where(x => x.LanguageId == LanguageId).First().Description,
                    NickName = x.NickName,
                    AdditionalCode = x.AdditionalCode,
                    Code = x.Code,
                    IsActive = x.IsActive,
                    BrandName = x.Brand.Name,
                    BrandIsDisplay = x.Brand.IsDisplay,
                    InsertDateTime = x.InsertDateTime,
                    FileName = x.ProductMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
                    FilePath = x.ProductMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
                    MediaTypeName = x.ProductMedias.OrderBy(x => x.Order).FirstOrDefault().Media.MediaType.Name,
                }).AsQueryable();
            //.Select(x => new ResultGetAllProductDto
            //{
            //    ProductId = x.ProductId,
            //    CategoryName = x.CategoryName,
            //    Name = x.Name,
            //    NickName = x.NickName,
            //    Code = x.Code,
            //    AdditionalCode = x.AdditionalCode,
            //    Description = x.Description,
            //    IsActive = x.IsActive,
            //    BrandName = x.BrandName,
            //    InsertDateTime = x.InsertDateTime,
            //    FileName = x.FileName,
            //    FilePath = x.FilePath,
            //    MediaTypeName = x.MediaTypeName,
            //})
            //.OrderByDescending(x => x.InsertDateTime)
            //.AsQueryable()
            //.AsSplitQuery();
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue.ToLower();
            List<ResultGetAllProductDto> lstAllProducts = new List<ResultGetAllProductDto>();
            if (qryGetAllProduct != null)
            {
                //if (strParameter.Length == 0)
                //{
                //    lstAllProducts = lstAllProducts.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                //}
                //else 
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryGetAllProduct = qryGetAllProduct.Where(x => x.Name.ToLower().Contains(strSearchValue) || x.Description.ToLower().Contains(strSearchValue)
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
                                    qryGetAllProduct = qryGetAllProduct.Where(x => x.Name.ToLower().Contains(strSearchValue));
                                    break;
                                }
                            case "code":
                                {
                                    qryGetAllProduct = qryGetAllProduct.Where(x => x.Code.Contains(strSearchValue));
                                    break;
                                }
                            case "description":
                                {
                                    qryGetAllProduct = qryGetAllProduct.Where(x => x.Description.ToLower().Contains(strSearchValue));
                                    break;
                                }
                            default:
                                break;
                        }
                    }
                    lstAllProducts = qryGetAllProduct.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }

                string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
                return new ResultDto<List<ResultGetAllProductDto>>()
                {
                    Data = lstAllProducts,
                    IsSuccess = true,
                    Message = strMessage,
                    ListCount = rowsCount
                };
            }
            else
            {
                string strMessage = ConstantKeys.ListErrorMessageOccurred; //"An error occurred while listing";
                return new ResultDto<List<ResultGetAllProductDto>>()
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
                var qryGetAllProduct = _context.Products.OrderByDescending(x => x.InsertDateTime)
                    .Where(x => x.CategoryId == Request.CategoryId)
                    .Select(x => new ResultGetAllProductDto()
                    {
                        lstProductModelForProductList = x.ProductModels.Select(item => new ProductModelForProductListDto
                        {
                            ProductModelName = item.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                                item.Name.ToLower() == "withoutmodel" ? "" : item.Name :
                                item.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                            StockCount = item.ProductModelStocks.FirstOrDefault() != null ? item.ProductModelStocks.First().StockCount : 0,
                            lstPropertySubProperties = item.ProductModelPropertySubProperties
                                .Select(PS => new PropertySubPropertyForProductModelInProductListDto
                                {
                                    PropertyId = PS.PropertySubProperty.PropertyId,
                                    PropertyName = PS.PropertySubProperty.Property.PropertyTranslates.FirstOrDefault() == null ?
                                        PS.PropertySubProperty.Property.Name :
                                        PS.PropertySubProperty.Property.PropertyTranslates.First().Name,
                                    SubPropertyName = PS.PropertySubProperty.SubProperty.SubPropertyTranslates.FirstOrDefault() == null ?
                                        PS.PropertySubProperty.SubProperty.Name :
                                        PS.PropertySubProperty.SubProperty.SubPropertyTranslates.First().Name
                                }).ToList(),
                            KeyWord = item.KeyWord
                        }).ToList(),
                        LstGuildForProductList = x.ProductsGuilds.Select(pg => new ProductGuildForProductListDto()
                        {
                            GuildName = pg.Guild.Name
                        }).ToList(),
                        ProductId = x.ID,
                        ProductMediaId = x.ProductMedias.Select(x => x.ID).FirstOrDefault(),
                        CategoryName = x.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                            x.Category.Name : x.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                        Name = x.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                            x.Name : x.ProductTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                        Description = x.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                            x.Description : x.ProductTranslates.Where(x => x.LanguageId == LanguageId).First().Description,
                        NickName = x.NickName,
                        AdditionalCode = x.AdditionalCode,
                        Code = x.Code,
                        IsActive = x.IsActive,
                        BrandName = x.Brand.Name,
                        InsertDateTime = x.InsertDateTime,
                        FileName = x.ProductMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
                        FilePath = x.ProductMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
                        MediaTypeName = x.ProductMedias.OrderBy(x => x.Order).FirstOrDefault().Media.MediaType.Name,
                    }).AsQueryable();

                string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
                string strSearchValue = Request.parameterAndSearchValue.SearchValue;
                List<ResultGetAllProductDto> lstAllProducts = new List<ResultGetAllProductDto>();
                if (qryGetAllProduct != null)
                {
                    //if (strParameter.Length == 0)
                    //{
                    //    lstAllProducts = lstAllProducts.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                    //}
                    //else 
                    if (strParameter.Contains("All") || strParameter[0] == "")
                    {
                        qryGetAllProduct = qryGetAllProduct.Where(x => x.Name.Contains(strSearchValue) || x.Description.Contains(strSearchValue)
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
                                        qryGetAllProduct = qryGetAllProduct.Where(x => x.Name.Contains(strSearchValue));
                                        break;
                                    }
                                case "code":
                                    {
                                        qryGetAllProduct = qryGetAllProduct.Where(x => x.Code.Contains(strSearchValue));
                                        break;
                                    }
                                case "description":
                                    {
                                        qryGetAllProduct = qryGetAllProduct.Where(x => x.Description.Contains(strSearchValue));
                                        break;
                                    }
                                default:
                                    break;
                            }
                        }
                        lstAllProducts = qryGetAllProduct.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                    }

                    string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
                    return new ResultDto<List<ResultGetAllProductDto>>()
                    {
                        Data = lstAllProducts,
                        IsSuccess = true,
                        Message = strMessage,
                        ListCount = rowsCount
                    };
                }
                else
                {
                    string strMessage = ConstantKeys.ListErrorMessageOccurred;// "An error occurred while listing";
                    return new ResultDto<List<ResultGetAllProductDto>>()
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
                return new ResultDto<List<ResultGetAllProductDto>>()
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
            var qryGetAllProduct = _context.Products.OrderByDescending(x => x.InsertDateTime)
                .Select(x => new ResultGetAllProductDto()
                {
                    lstProductModelForProductList = x.ProductModels.Select(item => new ProductModelForProductListDto
                    {
                        ProductModelName = item.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                            item.Name.ToLower() == "withoutmodel" ? "" : item.Name :
                            item.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                        StockCount = item.ProductModelStocks.FirstOrDefault() != null ? item.ProductModelStocks.First().StockCount : 0,
                        lstPropertySubProperties = item.ProductModelPropertySubProperties
                            .Select(PS => new PropertySubPropertyForProductModelInProductListDto
                            {
                                PropertyId = PS.PropertySubProperty.PropertyId,
                                PropertyName = PS.PropertySubProperty.Property.PropertyTranslates.FirstOrDefault() == null ?
                                    PS.PropertySubProperty.Property.Name :
                                    PS.PropertySubProperty.Property.PropertyTranslates.First().Name,
                                SubPropertyName = PS.PropertySubProperty.SubProperty.SubPropertyTranslates.FirstOrDefault() == null ?
                                    PS.PropertySubProperty.SubProperty.Name :
                                    PS.PropertySubProperty.SubProperty.SubPropertyTranslates.First().Name
                            }).ToList(),
                        KeyWord = item.KeyWord
                    }).ToList(),
                    LstGuildForProductList = x.ProductsGuilds.Select(pg => new ProductGuildForProductListDto()
                    {
                        GuildName = pg.Guild.Name
                    }).ToList(),
                    ProductId = x.ID,
                    ProductMediaId = x.ProductMedias.Select(x => x.ID).FirstOrDefault(),
                    CategoryName = x.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                        x.Category.Name : x.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                    Name = x.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                        x.Name : x.ProductTranslates.Where(x => x.LanguageId == LanguageId).First().Name,
                    Description = x.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ?
                        x.Description : x.ProductTranslates.Where(x => x.LanguageId == LanguageId).First().Description,
                    NickName = x.NickName,
                    AdditionalCode = x.AdditionalCode,
                    Code = x.Code,
                    IsActive = x.IsActive,
                    BrandName = x.Brand.Name,
                    InsertDateTime = x.InsertDateTime,
                    FileName = x.ProductMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
                    FilePath = x.ProductMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
                    MediaTypeName = x.ProductMedias.OrderBy(x => x.Order).FirstOrDefault().Media.MediaType.Name,
                }).AsQueryable();
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllProductDto> lstAllProducts = new List<ResultGetAllProductDto>();
            if (qryGetAllProduct != null)
            {
                //if (strParameter.Length == 0)
                //{
                //    lstAllProducts = lstAllProducts.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                //}
                //else 
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryGetAllProduct = qryGetAllProduct.Where(x => x.Name.Contains(strSearchValue) || x.Description.Contains(strSearchValue)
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
                                    qryGetAllProduct = qryGetAllProduct.Where(x => x.Name.Contains(strSearchValue));
                                    break;
                                }
                            case "code":
                                {
                                    qryGetAllProduct = qryGetAllProduct.Where(x => x.Code.Contains(strSearchValue));
                                    break;
                                }
                            case "description":
                                {
                                    qryGetAllProduct = qryGetAllProduct.Where(x => x.Description.Contains(strSearchValue));
                                    break;
                                }
                            default:
                                break;
                        }
                    }
                    lstAllProducts = qryGetAllProduct.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }

                string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
                return new ResultDto<List<ResultGetAllProductDto>>()
                {
                    Data = lstAllProducts,
                    IsSuccess = true,
                    Message = strMessage,
                    ListCount = rowsCount
                };
            }
            else
            {
                string strMessage = ConstantKeys.ListErrorMessageOccurred; //"An error occurred while listing";
                return new ResultDto<List<ResultGetAllProductDto>>()
                {
                    Data = null,
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
    }
}