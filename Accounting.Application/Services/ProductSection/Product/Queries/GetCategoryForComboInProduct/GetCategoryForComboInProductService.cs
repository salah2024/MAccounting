using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetCategoryForComboInProduct;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.ProductSection.Product.Queries.GetCategoryForComboInProduct;

public class GetCategoryForComboInProductService : IGetCategoryForComboInProductService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetCategoryForComboInProductService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    private List<ResultGetCategoryForComboInProductDto> GetCategoryWithHeader(List<ResultGetCategoryForComboInProductDto> lstFreeCategory,
        List<ResultGetCategoryForComboInProductDto> lstAllCategory, Guid? ParentId)
    {
        ResultGetCategoryForComboInProductDto Result =
            new ResultGetCategoryForComboInProductDto();
        foreach (var item in lstAllCategory)
        {
            if (item.CategoryId == ParentId)
            {
                Result = item;
                if (!lstFreeCategory.Any(x => x.CategoryId == item.CategoryId))
                    lstFreeCategory.Add(item);
                break;
            }
        }

        if (Result.ParentId != null)
        {
            GetCategoryWithHeader(lstFreeCategory, lstAllCategory, Result.ParentId);
        }

        return lstFreeCategory;
    }
    public ResultDto<List<ResultGetCategoryForComboInProductDto>> GetCategoryForComboInProduct()//RequestGetCategoryForComboInProductDto Request)
    {
        Guid LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken(); //Guid.Parse(LangId);
        var AllCategoryQry = _context.Categories.Where(x => x.IsActive == true)
            .Select(x => new ResultGetCategoryForComboInProductDto()
            {
                ParentId = x.ParentId,
                CategoryId = x.ID,
                CategoryName = x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
                //IsNode = !_context.Categories.Any(xx => xx.ParentId == x.ID),
                IsNode = !x.Children.Any(xx => xx.ParentId == x.ID),
            }).AsQueryable();
        List<ResultGetCategoryForComboInProductDto> AllCategory = new List<ResultGetCategoryForComboInProductDto>();
        //if (Request.CategoryName.Length!=0)
        //{
        //    AllCategory = AllCategoryQry.Where(x => x.CategoryName.Contains(Request.CategoryName)).ToList();
        //    List<ResultGetCategoryForComboInProductDto> NewAllCategory = new List<ResultGetCategoryForComboInProductDto>();
        //    foreach (var item in AllCategory)
        //    {
        //        NewAllCategory.Add(item);
        //        AllCategory = GetCategoryWithHeader(NewAllCategory, AllCategoryQry.ToList(), item.ParentId);
        //    }
        //}
        //else
        //{
        //    AllCategory = AllCategoryQry.Where(x => x.ParentId==Request.ParentId).ToList();
        //}
        AllCategory = AllCategoryQry.ToList();
        return new ResultDto<List<ResultGetCategoryForComboInProductDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = AllCategory,
            ListCount = AllCategory.Count
        };
    }
}
//public class RequestGetCategoryForComboInProductDto
//{
//    public string CategoryName { get; set; }
//    public Guid? ParentId { get; set; }
//}