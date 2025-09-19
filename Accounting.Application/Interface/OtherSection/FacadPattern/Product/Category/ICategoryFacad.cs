using Accounting.Application.Interface.ProductSection.Category.Commands.ArrangementAllCategoryCode;
using Accounting.Application.Interface.ProductSection.Category.Commands.DeleteCategory;
using Accounting.Application.Interface.ProductSection.Category.Commands.DeleteCategoryMedia;
using Accounting.Application.Interface.ProductSection.Category.Commands.GetAllCategoryMedia;
using Accounting.Application.Interface.ProductSection.Category.Commands.InsertCategoryMedia;
using Accounting.Application.Interface.ProductSection.Category.Commands.InsertNewCategory;
using Accounting.Application.Interface.ProductSection.Category.Commands.UpdateActiveDeActiveCategory;
using Accounting.Application.Interface.ProductSection.Category.Commands.UpdateCategory;
using Accounting.Application.Interface.ProductSection.Category.Commands.UpdateCategoryParent;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetAllCategoriesForCombo;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetAllCategory;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetAllCategoryForCombo;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetCategoryForDetails;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetCategoryMediaWithId;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetCategoryWithId;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetGenerateCodeForCategoryInsert;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetMediaTypeForCategoryMedia;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.Category;

public interface ICategoryFacad
{
    IInsertNewCategoryService insertNewCategoryService { get; }
    IUpdateCategoryService updateCategoryService { get; }
    IUpdateCategoryParentService updateCategoryParentService { get; }
    IUpdateActiveDeActiveCategoryService updateActiveDeActiveCategoryService { get; }
    IDeleteCategoryService deleteCategoryService { get; }
    IGetAllCategoryService getAllCategoryService { get; }
    IGetCategoryForDetailsService getCategoryForDetailsService { get; }
    IGetCategoryWithIdService getCategoryWithIdService { get; }
    IGetGenerateCodeForCategoryInsertService getGenerateCodeForCategoryInsertService { get; }
    IInsertCategoryMediaService insertCategoryMediaService { get; }
    IDeleteCategoryMediaService deleteCategoryMediaService { get; }
    IGetAllCategoryMediaService getAllCategoryMediaService { get; }
    IGetMediaTypeForCategoryMediaService getMediaTypeForCategoryMediaService { get; }
    IGetCategoryMediaWithIdService getCategoryMediaWithIdService { get; }
    IGetAllCategoryForComboService getAllCategoryForComboService { get; }
    IArrangementAllCategoryCodeService arrangementAllCategoryCodeService { get; }
    IGetAllCategoriesForComboService GetAllCategoriesForComboService { get; }
}