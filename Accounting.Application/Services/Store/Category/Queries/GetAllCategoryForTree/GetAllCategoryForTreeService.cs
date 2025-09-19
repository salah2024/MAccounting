using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Category.Queries.GetAllCategoryForTree;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.Category.Queries.GetAllCategoryForTree
{
    public class GetAllCategoryForTreeService : IGetAllCategoryForTreeService
    {
        private IDataBaseContext _context;

        public GetAllCategoryForTreeService(IDataBaseContext context)
        {
            _context = context;
        }

        public ResultDto<List<ResultGetAllCategoryForTreeDto>> GetAllCategoryForTree(AllCategoryForTreeDto Request)
        {
            Guid LanguageId = _context.BaseInfos.Where(x => x.Name.ToLower() == Request.LangName.ToLower()).FirstOrDefault().ID;
            var GetAllCategory = _context.Categories.OrderBy(x => x.Code).Select(x => new ResultGetAllCategoryForTreeDto
            {
                id = x.ID.ToString(),
                parent = x.ParentId==null?"#":x.ParentId.ToString(),
                text = x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,
            }).AsQueryable().ToList();
            return new ResultDto<List<ResultGetAllCategoryForTreeDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = GetAllCategory,
                ListCount = GetAllCategory.Count()
            };
        }
    }
}

public class ResultGetAllCategoryForTreeDto
{
    public string id { get; set; }
    public string parent { get; set; }
    public string text { get; set; }
}
public class AllCategoryForTreeDto
{
    public string LangName { get; set; }
}
