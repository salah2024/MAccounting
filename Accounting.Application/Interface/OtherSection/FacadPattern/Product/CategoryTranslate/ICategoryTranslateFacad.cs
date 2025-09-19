using Accounting.Application.Interface.ProductSection.CategoryTranslate.Commands.DeleteCategoryTranslate;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Commands.InsertCategoryTranslate;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Commands.UpdateCategoryTranslate;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Queries.GetAllCategoryTranslate;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Queries.GetAllLanguageForCategoryTranslate;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Queries.GetCategoryTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.CategoryTranslate;

public interface ICategoryTranslateFacad
{
    IGetAllCategoryTranslateService getAllCategoryTranslateService { get; }
    IInsertCategoryTranslateService insertCategoryTranslateService { get; }
    IGetCategoryTranslateWithIdService getCategoryTranslateWithIdService { get; }
    IUpdateCategoryTranslateService updateCategoryTranslateService { get; }
    IDeleteCategoryTranslateService deleteCategoryTranslateService { get; }
    IGetAllLanguageForCategoryTranslateService getAllLanguageForCategoryTranslateService { get; }
}