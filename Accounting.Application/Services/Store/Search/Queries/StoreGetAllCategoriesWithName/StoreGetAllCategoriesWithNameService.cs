using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Search.StoreGetAllCategoriesWithName;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Accounting.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.Search.Queries.StoreGetAllCategoriesWithName;

public class StoreGetAllCategoriesWithNameService : IStoreGetAllCategoriesWithNameService
{
    private IDataBaseContext _context;

    public StoreGetAllCategoriesWithNameService(IDataBaseContext context)
    {
        _context = context;
    }

    private List<string> GetAllParent(clsCategory Category, List<string> lst,Guid? LanguageId)
    {
        string strCatName = Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
            Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : Category.Name;
        if (Category.ParentId != null)
        {
            lst.Add(strCatName);
            GetAllParent(Category.Category, lst,LanguageId);
        }
        else
            lst.Add(strCatName);
        return lst;
    }

    public ResultDto<List<ResultStoreGetAllCategoriesWithNameDto>> StoreGetAllCategoriesWithName(RequestStoreGetAllCategoriesOrProductsWithNameDto Request)
    {
        int rowsCount = 0;
        Guid? LanguageId = _context.BaseInfos.Where(x => x.Name.ToLower() == Request.LangName.ToLower()).FirstOrDefault().ID;
        List<clsCategory> lstCategory = _context.Categories.Include(x => x.CategoryTranslates).Include(x => x.Category).Include(x => x.Children).Include(x => x.CategoryMedias)
            .Where(Cat => (
                Cat.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    Cat.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name.ToLower().Contains(Request.Name.ToLower()) :
                    Cat.Name.ToLower().Contains(Request.Name.ToLower())
            ) || Cat.Children.Any(m => Cat.ID == m.ParentId)).ToList()
            .Where(x => x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                x.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name.ToLower().Contains(Request.Name.ToLower()) :
                x.Name.ToLower().Contains(Request.Name.ToLower())).ToList();
        List<ResultStoreGetAllCategoriesWithNameDto> lstCat = new List<ResultStoreGetAllCategoriesWithNameDto>();
        if (lstCategory != null)
        {
            foreach (var item in lstCategory)
            {
                List<string> lst = new List<string>();
                lst = GetAllParent(item, lst, LanguageId);
                string strName = "";
                if (lst.Count >= 1)
                {
                    for (int i = lst.Count - 1; i >= 0; i--)
                    {
                        if ((i - 1) < 0)
                            strName += lst[i];
                        else
                            strName += lst[i] + " / ";
                    }
                }
                ResultStoreGetAllCategoriesWithNameDto Cat = new ResultStoreGetAllCategoriesWithNameDto
                {
                    CategoryId = item.ID,
                    CategoryName = item.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        item.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : item.Name,
                    ParentName = strName,
                    FileName = item.CategoryMedias.Count != 0 ? item.CategoryMedias != null ? item.CategoryMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName : "" : "",
                    FilePath = item.CategoryMedias.Count != 0 ? item.CategoryMedias != null ? item.CategoryMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath : "" : "",
                    //ContentType = item.CategoryMedias!= null?item.CategoryMedias.OrderBy(x => x.Order).FirstOrDefault().Media.ContentType:"",
                };
                lstCat.Add(Cat);
            }
        }
        return new ResultDto<List<ResultStoreGetAllCategoriesWithNameDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstCat,
            ListCount = rowsCount
        };
    }
}

public class GetAllCategoriesWithNameDto
{
    public Guid ID { get; set; }
    public ICollection<clsCategoryTranslate> CategoryTranslates { get; set; }
    public ICollection<clsCategoryMedia> CategoryMedias { get; set; }
    public clsCategory Category { get; set; }
    public ICollection<clsCategory> Children { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
}