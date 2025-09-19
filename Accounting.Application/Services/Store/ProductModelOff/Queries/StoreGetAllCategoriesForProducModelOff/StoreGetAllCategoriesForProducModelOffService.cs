using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelOff.Queries.StoreGetAllCategoriesForProducModelOff;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.ProductModelOff.Queries.StoreGetAllCategoriesForProducModelOff;

public class StoreGetAllCategoriesForProducModelOffService: IStoreGetAllCategoriesForProducModelOffService
{
    private IDataBaseContext _context;
    public StoreGetAllCategoriesForProducModelOffService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultStoreGetAllCategoriesForProducModelOffDto>> GetCategoryForComboInProduct(string LangId)
    {
        Guid LanguageId = Guid.Parse(LangId);
        var AllCategoryQry = _context.Categories.Where(x => x.IsActive == true).Select(x => new ResultStoreGetAllCategoriesForProducModelOffDto()
        {
            ParentId = x.ParentId,
            CategoryId = x.ID,
            CategoryName = x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                x.Name,
            IsNode = !_context.Categories.Any(xx => xx.ParentId == x.ID),
        }).AsQueryable();
        List<ResultStoreGetAllCategoriesForProducModelOffDto> AllCategory = new List<ResultStoreGetAllCategoriesForProducModelOffDto>();
        AllCategory = AllCategoryQry.ToList();
        return new ResultDto<List<ResultStoreGetAllCategoriesForProducModelOffDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = AllCategory,
            ListCount = AllCategory.Count
        };
    }
}