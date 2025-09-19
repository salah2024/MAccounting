using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Queries.GetCategoryForInsertProductModelStock;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelStock.Queries.GetCategoryForInsertProductModelStock;

public class StoreGetCategoryForInsertProductModelStockService : IStoreGetCategoryForInsertProductModelStockService
{
    private IDataBaseContext _context;

    public StoreGetCategoryForInsertProductModelStockService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetCategoryForInsertProductModelStockDto>> GetCategoryForInsertProductModelStock(string languageId)
    {
        Guid LanguageId = Guid.Parse(languageId);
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