using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetAllCategory;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.ProductSection.Category.Queries.GetAllCategory;

public class GetAllCategoryService: IGetAllCategoryService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetAllCategoryService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public ResultDto<List<ResultGetAllCategoryDto>> GetAllCategory(RequestGetAllCategoryDto Request)
    {

        Guid LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();//Guid.Parse(LangId);
        int rowsCount = 0;
        var qurGetAllCategory = _context.Categories.Select(x => new ResultGetAllCategoryDto
        {
            Id = x.ID,
            CategoryMediaId = x.CategoryMedias.Select(x => x.ID).FirstOrDefault(),
            ParentId = x.ParentId,
            Name = x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
            Description = x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description : x.Description,
            Code = x.Code,
            IsActive = x.IsActive,
            IsNode = !x.Children.Any(xx => xx.ParentId == x.ID),
        }).OrderBy(x => x.Code).AsQueryable();

        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultGetAllCategoryDto> lstAllCategories = new List<ResultGetAllCategoryDto>();
        if (qurGetAllCategory != null)
        {
            //if (strParameter.Length == 0)
            //{
            //    lstAllCategories = lstAllCategories.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            //}
            //else 
            if (strParameter.Contains("All") || strParameter.Length - 1 == 0)
            {
                qurGetAllCategory = qurGetAllCategory.Where(x => x.Name.Contains(strSearchValue)
                                                                 || x.Code.Contains(strSearchValue) || x.Description.Contains(strSearchValue));
                lstAllCategories = qurGetAllCategory.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "name":
                        {
                            qurGetAllCategory = qurGetAllCategory.Where(x => x.Name.Contains(strSearchValue));
                            break;
                        }
                        case "code":
                        {
                            qurGetAllCategory = qurGetAllCategory.Where(x => x.Code.Contains(strSearchValue));
                            break;
                        }
                        case "description":
                        {
                            qurGetAllCategory = qurGetAllCategory.Where(x => x.Description.Contains(strSearchValue));
                            break;
                        }
                        default:
                            break;
                    }
                }
                lstAllCategories = qurGetAllCategory.ToList();
            }
        }
        var result = qurGetAllCategory.ToList();
        return new ResultDto<List<ResultGetAllCategoryDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = result,
            ListCount = rowsCount
        };
    }
}