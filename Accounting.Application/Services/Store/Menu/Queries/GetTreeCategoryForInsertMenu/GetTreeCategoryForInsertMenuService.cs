using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Queries.GetTreeCategoryForInsertMenu;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.Store.Menu.Queries.GetTreeCategoryForInsertMenu;

public class GetTreeCategoryForInsertMenuService: IGetTreeCategoryForInsertMenuService
{
    private IDataBaseContext _context;

    public GetTreeCategoryForInsertMenuService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetTreeCategoryForInsertMenuDto>> GetTreeCategoryForInsertMenu(ResultGetTokenDto resultGetTokenDto)
    {
        var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var AllCategoryQry = _context.Categories.Where(x => x.IsActive == true)
            .Select(x => new ResultGetTreeCategoryForInsertMenuDto()
            {
                ParentId = x.ParentId,
                Id = x.ID,
                Name = x.CategoryTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                    x.CategoryTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault().Name : x.Name,
            }).AsQueryable();
        List<ResultGetTreeCategoryForInsertMenuDto> AllCategory = new List<ResultGetTreeCategoryForInsertMenuDto>();
        AllCategory = AllCategoryQry.ToList();
        return new ResultDto<List<ResultGetTreeCategoryForInsertMenuDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = AllCategory,
            ListCount = AllCategory.Count
        };
    }
}

public class ResultGetTreeCategoryForInsertMenuDto
{
    public Guid? ParentId { get; set; }
    public Guid Id { get; set; }
    public string Name { get; set; }
}