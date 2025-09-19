using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Search.StoreGetAllProductModelsWithName;
using Accounting.Application.Services.Store.Search.Queries.StoreGetAllCategoriesWithName;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.Search.Queries.StoreGetAllProductModelsWithName;

public class StoreGetAllProductModelsWithNameService : IStoreGetAllProductModelsWithNameService
{
    private IDataBaseContext _context;
    public StoreGetAllProductModelsWithNameService(IDataBaseContext context)
    {
        _context = context;
    }

    private List<string> GetAllParent(clsCategory Category, List<string> lst,Guid? LanguageId)
    {
        string CatName = Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
            Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
            Category.Name;
        if (Category.ParentId != null)
        {
            lst.Add(CatName);
            GetAllParent(Category.Category, lst, LanguageId);
        }
        else
            lst.Add(CatName);
        return lst;
    }

    public ResultDto<List<ResultStoreGetAllProductModelsWithNameDto>> StoreGetAllProductModelsWithName(RequestStoreGetAllCategoriesOrProductsWithNameDto Request)
    {
        int rowsCount = 0;
        Guid? LanguageId = _context.BaseInfos.Where(x => x.Name.ToLower() == Request.LangName.ToLower()).FirstOrDefault().ID;
        List<ResultStoreGetAllProductModelsWithNameDto> lstProductModel = _context.ProductModels
            .Where(x => x.Name.ToLower().Contains(Request.Name.ToLower())
                        || x.Description.ToLower().Contains(Request.Name.ToLower())
                        || x.Product.Name.ToLower().Contains(Request.Name.ToLower())
                        || x.Product.Description.ToLower().Contains(Request.Name.ToLower()))
            .Select(PM => new ResultStoreGetAllProductModelsWithNameDto
            {
                AdditionalCode = PM.AdditionalCode,
                CategoryId = PM.Product.CategoryId,
                ProductModelId = PM.Product.ID,
                BrandName = PM.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    PM.Product.Brand.BrandTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    PM.Product.Brand.Name,
                ProductName = PM.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    PM.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    PM.Product.Name,
                ProductModelName = PM.Name.ToLower() == "withoutmodel" ? "" : PM.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    PM.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                    PM.Name,
                FileName = PM.ProductModelMedias != null ? PM.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName : "",
                FilePath = PM.ProductModelMedias != null ? PM.ProductModelMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath : "",
            }).ToList();
        List<clsCategory> lstCategory = _context.Categories.Include(x=>x.CategoryTranslates)
            .Where(Cat => lstProductModel.Select(x => x.CategoryId)
                .Contains(Cat.ID) || Cat.Children.Any(m => Cat.ID == m.ParentId)).ToList();

        foreach (var item in lstProductModel)
        {
            List<string> lst = new List<string>();
            lst = GetAllParent(lstCategory.FirstOrDefault(x => x.ID == item.CategoryId), new List<string>(),LanguageId);
            string strName = "";
            if (lst.Count > 1)
            {
                for (int i = lst.Count - 1; i >= 0; i--)
                {
                    if ((i - 1) < 0)
                        strName += lst[i];
                    else
                        strName += lst[i] + " / ";
                }
            }
            item.CategoryName = strName;
        }

        return new ResultDto<List<ResultStoreGetAllProductModelsWithNameDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstProductModel,
            ListCount = rowsCount
        };
    }
}