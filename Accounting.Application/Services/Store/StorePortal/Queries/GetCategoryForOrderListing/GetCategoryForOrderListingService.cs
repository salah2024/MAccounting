using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.StorePortal.Queries.GetCategoryForOrderListing;
using Accounting.Application.Services.Store.ProductModelStock.Queries.GetCategoryForInsertProductModelStock;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Store.StorePortal.Queries.GetCategoryForOrderListing;

public class GetCategoryForOrderListingService: IGetCategoryForOrderListingService
{
    private IDataBaseContext _context;
    private IHttpContextAccessor _httpContextAccessor;

    public GetCategoryForOrderListingService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    public ResultDto<List<ResultGetCategoryForInsertProductModelStockDto>> GetCategoryForOrderListing()
    {
        Guid LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        var AllCategoryQry = _context.Categories.Where(x => x.IsActive == true).Select(x => new ResultGetCategoryForInsertProductModelStockDto()
        {
            ParentId = x.ParentId,
            CategoryId = x.ID,
            CategoryName = x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                x.Name,
            IsNode = !x.Children.Any(xx => xx.ParentId == x.ID),
        }).AsQueryable();
        List<ResultGetCategoryForInsertProductModelStockDto> AllCategory = new List<ResultGetCategoryForInsertProductModelStockDto>();
        AllCategory = AllCategoryQry.ToList();
        return new ResultDto<List<ResultGetCategoryForInsertProductModelStockDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = AllCategory,
            ListCount = AllCategory.Count
        };
    }
}
