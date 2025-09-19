using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Queries.GetPMWithCategoryIdForInsertMenu;
using Accounting.Application.Services.Store.Common;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.Pagination;

namespace Accounting.Application.Services.Store.Menu.Queries.GetPMWithCategoryIdForInsertMenu;

public class GetPMWithCategoryIdForInsertMenuService: IGetPMWithCategoryIdForInsertMenuService
{
    private IDataBaseContext _context;

    public GetPMWithCategoryIdForInsertMenuService(IDataBaseContext context)
    {
        _context = context;
    }

    private List<Guid?> GetCategories(string[]? lstCategoryId, List<Guid?> lstgCategory)
    {
        foreach (var CatId in lstCategoryId)
        {
            if (CatId != "")
            {
                Guid gCatId = Guid.Parse(CatId);
                var Category = _context.Categories.Where(x => x.ParentId == gCatId).ToList();
                if (Category.Count != 0)
                {
                    foreach (var item in Category)
                    {
                        GetCategories(item.ID.ToString().Split(','), lstgCategory);
                    }
                }
                else
                {
                    lstgCategory.Add(gCatId);
                }
            }
        }
        return lstgCategory;
    }

    private List<GetAllProductModelPropertySubPropertyStringDto>
        GetPropertySubPropertyNames(List<GetAllProductModelPropertySubPropertyIdsDto> lstPSIds)
    {
        List<GetAllProductModelPropertySubPropertyDto> lstPMPS =
            new List<GetAllProductModelPropertySubPropertyDto>();
        foreach (var item in lstPSIds)
        {
            GetAllProductModelPropertySubPropertyDto PS
                = new GetAllProductModelPropertySubPropertyDto();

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

        List<GetAllProductModelPropertySubPropertyStringDto> lstPMPSString =
            new List<GetAllProductModelPropertySubPropertyStringDto>();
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
            GetAllProductModelPropertySubPropertyStringDto PSString =
                new GetAllProductModelPropertySubPropertyStringDto();
            PSString.PropertyName = P.PropertyName;
            PSString.SubPropertyNames = SubPropertys;
            lstPMPSString.Add(PSString);
        }
        return lstPMPSString;
    }
    public ResultDto<List<ResultPMWithCategoryIdForInsertMenuDto>> 
        GetPMWithCategoryIdForInsertMenu(RequestGetAllPMWithCategoryIdForInsertMenuDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        Guid LanguageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var AllProductModel = _context.ProductModels
            .Select(x => new ResultPMWithCategoryIdForInsertMenuDto
            {
                CategoryId = x.Product.CategoryId,
                AdditionalCode = x.AdditionalCode,
                CategoryName = x.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Product.Category.Name,
                ProductModelShowName = x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    x.Product.Name + " - " +
                    (x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.Name.ToLower() != "withoutmodel" ? " " + x.Name : ""),
                ProductModelId = x.ID,
                BrandName = x.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Product.Brand.Name,
                FileName = x.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName,
                FilePath = x.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath,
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
            }).OrderBy(x => x.AdditionalCode).AsQueryable();
        if (Request.CategoryId != null && Request.CategoryId != "")
        {
            List<Guid?> lstCategoryIds = new List<Guid?>();
            string[] lstCatString = Request.CategoryId.Split(',');
            lstCategoryIds = GetCategories(lstCatString, lstCategoryIds);
            AllProductModel = AllProductModel.Where(x => lstCategoryIds.Contains(x.CategoryId));
        }

        int rowsCount = 0;
        List<ResultPMWithCategoryIdForInsertMenuDto> lstPMS =
            AllProductModel.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();

        if (lstPMS != null)
        {
            List<Guid> lstProductModelId = new List<Guid>();
            foreach (var item in lstPMS)
            {
                lstProductModelId.Add(item.ProductModelId);
            }

            foreach (var item in lstPMS)
            {
                item.lstPropertySubPropertyNames = item.lstPropertySubPropertyIds.Count != 0
                    ? GetPropertySubPropertyNames(item.lstPropertySubPropertyIds)
                    : new List<GetAllProductModelPropertySubPropertyStringDto>();
            }
        }

        string strMessage = "the list was return correctly";
        return new ResultDto<List<ResultPMWithCategoryIdForInsertMenuDto>>()
        {
            Data = lstPMS,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}

public class ResultPMWithCategoryIdForInsertMenuDto
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string BrandName { get; set; }
    public string AdditionalCode { get; set; }
    public Guid ProductModelId { get; set; }
    public string ProductName { get; set; }
    public string ProductModelName { get; set; }
    public string ProductModelShowName { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public List<GetAllProductModelPropertySubPropertyIdsDto> lstPropertySubPropertyIds { get; set; }
    public List<GetAllProductModelPropertySubPropertyStringDto> lstPropertySubPropertyNames { get; set; }
}

public class RequestGetAllPMWithCategoryIdForInsertMenuDto
{
    public string? CategoryId { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}