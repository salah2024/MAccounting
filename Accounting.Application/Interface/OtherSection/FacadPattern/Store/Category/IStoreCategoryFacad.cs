using Accounting.Application.Interface.Store.Category.Queries.GetAllCategoryForTree;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Store.Category;

public interface IStoreCategoryFacad
{
    IGetAllCategoryForTreeService getAllCategoryForTreeService { get; }
}